using System.Diagnostics;
using System.Threading.Channels;
using Fury.Abstractions;
using Fury.Framework.Extensions;
using Fury.Framework.Operations;
using Fury.Framework.Statistics;

namespace Fury.Framework.Generation;

internal sealed class LoadWorker(
    IOperationProvider operationProvider,
    IStatisticsCollector statisticsCollector) : ILoadWorker
{
    private readonly record struct OperationContainer(Stopwatch Stopwatch, ValueTask<OperationResult> Task);

    private const int MaxWaitersCount = 4;
    private static readonly int WaitersCount = Math.Min(Environment.ProcessorCount, MaxWaitersCount);
    private readonly PulseGenerator _pulseGenerator = new();

    private Channel<OperationContainer> _waitChannel = Channel.CreateBounded<OperationContainer>(100);
    private CancellationTokenSource? _cts;
    private Task? _sendTask;
    private Task[]? _waitTasks;
    private bool _disposed;

    public async Task<TimeSpan> RunAsync(LoadWorkerRunSettings settings, CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        if (settings.CollectStatistics)
        {
            statisticsCollector.EnableCollecting();
        }
        else
        {
            statisticsCollector.DisableCollecting();
        }

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _waitChannel = Channel.CreateBounded<OperationContainer>(
            new BoundedChannelOptions(capacity: settings.TargetOps * WaitersCount)
            {
                SingleReader = false,
                SingleWriter = true,
                AllowSynchronousContinuations = false,
                FullMode = BoundedChannelFullMode.Wait
            });

        _sendTask = Task.Factory
            .StartNew(
                function: () => PulseLoopAsync(settings, _cts.Token),
                cancellationToken: _cts.Token,
                creationOptions: TaskCreationOptions.LongRunning,
                scheduler: TaskScheduler.Default)
            .Unwrap();

        _waitTasks = new Task[WaitersCount];
        for (var i = 0; i < WaitersCount; i++)
        {
            _waitTasks[i] = Task.Factory
                .StartNew(
                    function: () => WaitLoopAsync(_cts.Token),
                    cancellationToken: _cts.Token,
                    creationOptions: TaskCreationOptions.LongRunning,
                    scheduler: TaskScheduler.Default)
                .Unwrap();
        }

        await _sendTask.ConfigureAwait(false);
        await Task.WhenAll(_waitTasks).ConfigureAwait(false);

        return _pulseGenerator.Duration;
    }

    private async Task PulseLoopAsync(LoadWorkerRunSettings settings, CancellationToken cancellationToken)
    {
        var initialOps = settings.InitialOps;
        var targetOps = settings.TargetOps;

        var pulseSettings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = targetOps,
            Duration = settings.Duration,
            OnPulseCallback = OnPulseCallback
        };

        if (initialOps != targetOps)
        {
            pulseSettings.DynamicSettings = new PulseGeneratorDynamicPulsesSettings
            {
                Steps = settings.StepsCount,
                FromPulsesPerSecond = initialOps,
                ToPulsesPerSecond = targetOps,
                ChangingFunction = PulseGeneratorDynamicPulsesSettings.Linear(initialOps, targetOps)
            };
        }

        await _pulseGenerator.StartAsync(pulseSettings, cancellationToken).ConfigureAwait(false);

        _waitChannel.Writer.Complete();

        return;

        async ValueTask OnPulseCallback()
        {
            var operation = operationProvider.NextOperation();
            if (operation is null)
            {
                return;
            }

            var container = new OperationContainer(Stopwatch.StartNew(), operation.RunAsync(cancellationToken));

            await _waitChannel.Writer
                .WriteAsync(container, cancellationToken)
                .ConfigureAwait(false);

            statisticsCollector.IncrementOperationCounts();
        }
    }

    private async Task WaitLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var container = await _waitChannel.Reader.ReadAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    var result = await container.Task.ConfigureAwait(false);

                    switch (result.ResultType)
                    {
                        case OperationResultType.Unknown:
                            throw new InvalidOperationException("Unknown operation result");
                        case OperationResultType.Success:
                            statisticsCollector.IncrementSuccessCount();
                            break;
                        case OperationResultType.Error:
                            statisticsCollector.IncrementErrorCount();
                            break;
                        case OperationResultType.Timeout:
                            statisticsCollector.IncrementTimeoutCount();
                            break;
                        case OperationResultType.Cancelled:
                            statisticsCollector.IncrementCancelCount();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(result));
                    }

                    statisticsCollector.UpdateLatency(container.Stopwatch.Elapsed.TotalMicroseconds);
                }
                catch (Exception exception) when (exception is OperationCanceledException or TaskCanceledException)
                {
                    // Ignore
                }
                catch
                {
                    statisticsCollector.IncrementErrorCount();
                }
            }
        }
        catch (ChannelClosedException)
        {
            // Ignore
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        if (_cts is not null)
        {
            await _cts.CancelAsync().IgnoreCancellation().ConfigureAwait(false);
        }

        await _pulseGenerator.StopAsync().IgnoreCancellation().ConfigureAwait(false);
        _pulseGenerator.Dispose();

        if (_sendTask is not null)
        {
            await _sendTask.IgnoreCancellation().ConfigureAwait(false);
            _sendTask = null;
        }

        if (_waitTasks is not null)
        {
            foreach (var waitTask in _waitTasks)
            {
                await waitTask.IgnoreCancellation().ConfigureAwait(false);
            }

            _waitTasks = null;
        }

        _waitChannel.Writer.TryComplete();

        _cts?.Dispose();
        _cts = null;

        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}