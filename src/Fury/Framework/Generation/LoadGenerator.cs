using System.Diagnostics;
using Fury.Framework.Logging;
using Fury.Framework.Operations;
using Fury.Framework.Statistics;
using Fury.Framework.Statistics.Models;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.Logging;

namespace Fury.Framework.Generation;

internal sealed class LoadGenerator(
    ILogger<ILoadGenerator> logger,
    IBehaviorProfilesRegistrar behaviorProfilesRegistrar,
    IRealtimeStatisticsService realtimeStatisticsService) : ILoadGenerator
{
    private readonly List<LoadPhaseResult> _results = [];

    private readonly PeriodicTimer _realtimeStatisticsTimer =
        new(TimeSpan.FromSeconds(RealtimeStatisticsSettings.DefaultRefreshPeriodSeconds));

    private CancellationTokenSource? _cts;
    private StatisticsService? _statisticsService;
    private List<ILoadWorker>? _workers;
    private List<Task<TimeSpan>>? _workersTasks;
    private Task _realtimeStatisticsTask = Task.CompletedTask;
    private bool _isRunning;

    public async Task<LoadRunResult> RunAsync(
        LoadGeneratorRunSettings settings,
        CancellationToken cancellationToken)
    {
        ThrowIfRunning();
        _isRunning = true;

        try
        {
            await PrepareGeneratorAsync(settings, cancellationToken).ConfigureAwait(false);
            await RunGeneratorAsync(settings).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, exception.Message);
            throw;
        }

        return new LoadRunResult
        {
            RunSessionId = settings.RunSessionId,
            WorkersCount = settings.WorkerCount,
            TotalDuration = _statisticsService!.CollectingDuration,
            Phases = _results
        };
    }

    private void ThrowIfRunning()
    {
        if (_isRunning)
        {
            throw new InvalidOperationException($"{nameof(LoadGenerator)} already running");
        }
    }

    private async Task PrepareGeneratorAsync(LoadGeneratorRunSettings settings, CancellationToken cancellationToken)
    {
        await CleanUpAsync().ConfigureAwait(false);
        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        PrepareStatistics(settings);
    }

    private async Task CleanUpAsync()
    {
        await DisposeWorkersAsync().ConfigureAwait(false);
        await DisposeCancellationTokenSourceAsync().ConfigureAwait(false);
        ClearWorkers();
    }

    private Task DisposeWorkersAsync()
    {
        return Task.WhenAll(_workers?.Select(worker => worker.DisposeAsync().AsTask()) ?? []);
    }

    private async Task DisposeCancellationTokenSourceAsync()
    {
        if (_cts is not null)
        {
            await _cts.CancelAsync().ConfigureAwait(false);
            _cts.Dispose();
        }
    }

    private void ClearWorkers()
    {
        _workers?.Clear();
        _workersTasks?.Clear();
    }

    private void PrepareStatistics(LoadGeneratorRunSettings settings)
    {
        var capacity = (int)settings.LoadProfile.Phases
            .Max(phase => phase.TargetOps * phase.Duration.TotalSeconds);

        _statisticsService = new StatisticsService(capacity);

        if (settings.RealtimeStatistics.Enabled)
        {
            _realtimeStatisticsTask = Task.Factory
                .StartNew(
                    function: () => RealtimeStatisticsLoopAsync(
                        refreshPeriod: settings.RealtimeStatistics.RefreshPeriod,
                        cancellationToken: _cts!.Token),
                    cancellationToken: _cts!.Token,
                    creationOptions: TaskCreationOptions.LongRunning,
                    scheduler: TaskScheduler.Default)
                .Unwrap();
        }
    }

    private async Task RealtimeStatisticsLoopAsync(TimeSpan refreshPeriod, CancellationToken cancellationToken)
    {
        _realtimeStatisticsTimer.Period = refreshPeriod;

        while (await _realtimeStatisticsTimer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
        {
            var slice = _statisticsService!.GetStatisticsSlice();
            await realtimeStatisticsService.PushSliceAsync(slice, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RunGeneratorAsync(LoadGeneratorRunSettings settings)
    {
        var capacity = settings.WorkerCount;
        _workers = new List<ILoadWorker>(capacity);
        _workersTasks = new List<Task<TimeSpan>>(capacity);

        var sw = Stopwatch.StartNew();
        logger.LoadGenerationStarting();

        _statisticsService!.StartCollecting(settings.RunSessionId);
        await EnumerateLoadPhasesAsync(settings).ConfigureAwait(false);
        _statisticsService!.StopCollecting();

        logger.LoadGenerationCompleted(sw.Elapsed);

        _realtimeStatisticsTimer.Dispose();
        await _realtimeStatisticsTask.ConfigureAwait(false);
        await DisposeCancellationTokenSourceAsync().ConfigureAwait(false);
    }

    private async Task EnumerateLoadPhasesAsync(LoadGeneratorRunSettings generatorSettings)
    {
        foreach (var phase in generatorSettings.LoadProfile.Phases)
        {
            logger.LoadPhaseStarting(phase.TypeName, phase.Name);

            var phaseWorkerCount = (int)Math.Clamp(
                value: (double)phase.TargetOps / generatorSettings.WorkerCount,
                min: 1,
                max: generatorSettings.WorkerCount);

            var workerSettings = new LoadWorkerRunSettings
            {
                Duration = phase.Duration,
                InitialOps = Math.Max(1, phase.InitialOps / phaseWorkerCount),
                TargetOps = Math.Max(1, phase.TargetOps / phaseWorkerCount),
                StepsCount = phase is RampPhase rampPhase ? rampPhase.StepsCount : (int)phase.Duration.TotalSeconds,
                CollectStatistics = phase.CollectStatistics
            };

            _statisticsService!.StartPhaseCollecting(phase);
            var phaseDuration = await RunWorkersAsync(phaseWorkerCount, workerSettings).ConfigureAwait(false);
            _statisticsService.StopPhaseCollecting();

            /*
             * phaseDuration считается как максимальное время работы воркеров - это точнее,
             * чем секундомер в сервисе статистики, потому что ближе к секундомеру тактового генератора.
             */

            if (phase.CollectStatistics)
            {
                var statistics = CalculatePhaseStatistics();

                var phaseResult = new LoadPhaseResult
                {
                    RunSessionId = generatorSettings.RunSessionId,
                    PhaseTypeName = phase.TypeName,
                    PhaseName = phase.Name,
                    PhaseDuration = phaseDuration,
                    TargetOps = phase.TargetOps,
                    OperationsCount = statistics.PhaseOperationsCount,
                    SuccessCount = statistics.PhaseSuccessCount,
                    ErrorCount = statistics.PhaseErrorCount,
                    TimeoutCount = statistics.PhaseTimeoutCount,
                    CancelCount = statistics.PhaseCancelCount,
                    LatencyUnitsInSecond = statistics.Latencies.LatencyUnitsInSecond,
                    LatencyMean = statistics.Latencies.Mean,
                    LatencyP50 = statistics.Latencies.P50,
                    LatencyP95 = statistics.Latencies.P95,
                    LatencyP99 = statistics.Latencies.P99,
                    LatencyP999 = statistics.Latencies.P999
                };

                _results.Add(phaseResult);

                logger.LogInformation(phaseResult.ToString());
            }

            logger.LoadPhaseCompleted(phase.TypeName, phase.Name, phaseDuration);
        }
    }

    private async Task<TimeSpan> RunWorkersAsync(int workerCount, LoadWorkerRunSettings settings)
    {
        if (_workers is null || _workersTasks is null || _statisticsService is null || _cts is null)
        {
            return TimeSpan.Zero;
        }

        ClearWorkers();

        logger.LoadWorkersStarting(workerCount);

        for (var i = 0; i < workerCount; i++)
        {
            var worker = new LoadWorker(behaviorProfilesRegistrar.CreateOperationProvider(), _statisticsService);
            _workers.Add(worker);
            _workersTasks.Add(worker.RunAsync(settings, _cts.Token));
        }

        logger.LoadWorkersStarted(workerCount);

        var results = await Task.WhenAll(_workersTasks).ConfigureAwait(false);
        var averageTicks = results.Select(time => time.Ticks).Max();
        logger.LoadWorkersCompleted(workerCount);

        return TimeSpan.FromTicks(averageTicks);
    }

    private StatisticsSummary CalculatePhaseStatistics()
    {
        var sw = Stopwatch.StartNew();
        logger.StatisticsCalculationStarted();
        var statistics = _statisticsService!.GetStatisticsSummary();
        logger.StatisticsCalculationCompleted(sw.Elapsed);

        return statistics;
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeWorkersAsync().ConfigureAwait(false);
        await _realtimeStatisticsTask.ConfigureAwait(false);
        _realtimeStatisticsTimer.Dispose();
    }
}