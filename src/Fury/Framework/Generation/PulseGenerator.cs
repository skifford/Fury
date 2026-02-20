using System.Diagnostics;
using Fury.Framework.Extensions;

namespace Fury.Framework.Generation;

internal sealed class PulseGenerator : IDisposable
{
    private readonly record struct TickLoopSettings(
        Stopwatch Stopwatch,
        long IntervalTics,
        long TotalStepsCount,
        Func<ValueTask> OnPulseCallback);

    private readonly Stopwatch _stopwatch = new();
    private CancellationTokenSource _cts = new();
    private Task? _loopTask;
    private bool _isRunning;
    private bool _disposed;

    public TimeSpan Duration => _stopwatch.Elapsed;

    public Task StartAsync(PulseGeneratorStartSettings settings, CancellationToken cancellationToken)
    {
        if (_isRunning && _loopTask != null)
        {
            return _loopTask;
        }

        if (_loopTask?.IsCompleted == true)
        {
            _loopTask = null;
            _isRunning = false;
        }

        _isRunning = true;

        _cts.Dispose();
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _cts.CancelAfter(settings.Duration);

        _stopwatch.Start();

        _loopTask = settings.DynamicSettings is null
            ? StartTickLoopAsync(settings)
            : StartDynamicTickLoopAsync(settings);

        return _loopTask;
    }

    private async Task StartDynamicTickLoopAsync(PulseGeneratorStartSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings.DynamicSettings, nameof(settings.DynamicSettings));

        var changingSettings = settings.DynamicSettings;
        var currentStep = 0d;
        while (currentStep < changingSettings.Steps)
        {
            currentStep++;

            var stepSettings = new PulseGeneratorStartSettings
            {
                Duration = settings.Duration / changingSettings.Steps,
                PulsesPerSecond = (int)changingSettings.ChangingFunction.Invoke(currentStep / changingSettings.Steps),
                OnPulseCallback = settings.OnPulseCallback
            };

            await StartTickLoopAsync(stepSettings).IgnoreCancellation().ConfigureAwait(false);
        }
    }

    private Task StartTickLoopAsync(PulseGeneratorStartSettings settings)
    {
        var stepTicks = Stopwatch.Frequency / settings.PulsesPerSecond;

        var loopSettings = new TickLoopSettings(
            Stopwatch: new Stopwatch(),
            IntervalTics: stepTicks,
            TotalStepsCount: (long)Math.Ceiling((double)settings.Duration.Ticks / stepTicks),
            OnPulseCallback: settings.OnPulseCallback);

        return Task.Factory
            .StartNew(
                function: () => TickLoopAsync(loopSettings, _cts.Token),
                cancellationToken: _cts.Token,
                creationOptions: TaskCreationOptions.LongRunning,
                scheduler: TaskScheduler.Default)
            .Unwrap();
    }

    private static async Task TickLoopAsync(TickLoopSettings settings, CancellationToken cancellationToken)
    {
        const int msInS = 1000;
        const int spinWaitFactor = 5;
        var oneMsInTicks = Stopwatch.Frequency / msInS; // frequency - tics per second
        var spinWaitThresholdTicks = spinWaitFactor * oneMsInTicks;
        var spinWait = new SpinWait();

        settings.Stopwatch.Start();

        var stepsCount = 0L;
        try
        {
            while (stepsCount < settings.TotalStepsCount && !cancellationToken.IsCancellationRequested)
            {
                stepsCount++;

                await settings.OnPulseCallback.Invoke().ConfigureAwait(false);

                var expectedTick = settings.IntervalTics * stepsCount;
                var deltaTicks = expectedTick - settings.Stopwatch.ElapsedTicks;

                if (deltaTicks <= 0)
                {
                    continue;
                }

                if (deltaTicks >= spinWaitThresholdTicks)
                {
                    await Task.Delay(TimeSpan.FromTicks(deltaTicks), cancellationToken).ConfigureAwait(false);
                    continue;
                }

                while (settings.Stopwatch.ElapsedTicks < expectedTick && !cancellationToken.IsCancellationRequested)
                {
                    spinWait.SpinOnce();
                }
            }

            settings.Stopwatch.Stop();
        }
        catch (Exception exception) when (exception is OperationCanceledException or TaskCanceledException)
        {
            // Ignore
        }
        finally
        {
            settings.Stopwatch.Stop();
        }
    }

    public async Task StopAsync(TimeSpan timeout = default)
    {
        if (!_isRunning || _loopTask == null)
        {
            return;
        }

        if (timeout == TimeSpan.Zero)
        {
            await _cts.CancelAsync().ConfigureAwait(false);
        }
        else
        {
            _cts.CancelAfter(timeout);
            await Task.WhenAny(_loopTask, Task.Delay(timeout)).ConfigureAwait(false);
        }

        _loopTask = null;
        _isRunning = false;
        _stopwatch.Reset();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _cts.Dispose();
        _disposed = true;
    }
}