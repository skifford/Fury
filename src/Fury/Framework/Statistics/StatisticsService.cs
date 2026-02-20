using System.Buffers;
using System.Diagnostics;
using Fury.Framework.Statistics.Models;

namespace Fury.Framework.Statistics;

internal sealed class StatisticsService : IStatisticsService
{
    private readonly ArrayPool<double> _latencyPool = ArrayPool<double>.Shared;
    private readonly Stopwatch _loadRunStopwatch = new();
    private readonly Stopwatch _loadPhaseStopwatch = new();
    private readonly int _latenciesCapacity;

    private Guid _runSessionId;
    private string _currentPhaseName = nameof(LoadPhase);
    private string _currentPhaseTypeName = nameof(LoadPhase);

    private bool _enabled;
    private bool _disposed;

    private long _runOperationsCount;
    private long _runSuccessCount;
    private long _runErrorCount;
    private long _runTimeoutCount;
    private long _runCancelCount;

    private long _phaseOperationsCount;
    private long _phaseSuccessCount;
    private long _phaseErrorCount;
    private long _phaseTimeoutCount;
    private long _phaseCancelCount;

    private double[]? _latencies;
    private int _currentLatencyIndex;

    public StatisticsService(int latenciesCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(latenciesCapacity);
        _latenciesCapacity = latenciesCapacity;
        _latencies = _latencyPool.Rent(latenciesCapacity);
        _currentLatencyIndex = 0;
    }

    #region IStatisticsService Implementation

    public void Dispose()
    {
        if (_disposed || _latencies == null)
        {
            return;
        }

        _latencyPool.Return(_latencies);
        _latencies = null;
        _disposed = true;
    }

    public void StartCollecting(Guid runSessionId)
    {
        _runSessionId = runSessionId;
        EnableCollecting();
    }

    public void StopCollecting()
    {
        DisableCollecting();
    }

    public void StartPhaseCollecting(LoadPhase phase)
    {
        ResetPhaseCounters();
        _currentPhaseName = phase.Name;
        _currentPhaseTypeName = phase.TypeName;
        _loadPhaseStopwatch.Restart();
    }

    private void ResetPhaseCounters()
    {
        Interlocked.Exchange(ref _phaseOperationsCount, 0);
        Interlocked.Exchange(ref _phaseSuccessCount, 0);
        Interlocked.Exchange(ref _phaseErrorCount, 0);
        Interlocked.Exchange(ref _phaseTimeoutCount, 0);
        Interlocked.Exchange(ref _phaseCancelCount, 0);
    }

    public void StopPhaseCollecting()
    {
        _loadPhaseStopwatch.Stop();
    }

    #region IStatisticsCollector Implementation

    public void EnableCollecting()
    {
        Volatile.Read(ref _enabled);
        if (_enabled)
        {
            return;
        }

        Volatile.Write(ref _enabled, true);
        _loadRunStopwatch.Start();
        _loadPhaseStopwatch.Start();
    }

    public void DisableCollecting()
    {
        Volatile.Read(ref _enabled);
        if (!_enabled)
        {
            return;
        }

        Volatile.Write(ref _enabled, false);
        _loadRunStopwatch.Stop();
        _loadPhaseStopwatch.Stop();
    }

    public void IncrementOperationCounts(long count = 1L)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (!_enabled)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            Interlocked.Increment(ref _runOperationsCount);
            Interlocked.Increment(ref _phaseOperationsCount);
        }
    }

    public void IncrementSuccessCount(long count = 1L)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (!_enabled)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            Interlocked.Increment(ref _runSuccessCount);
            Interlocked.Increment(ref _phaseSuccessCount);
        }
    }

    public void IncrementErrorCount(long count = 1L)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (!_enabled)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            Interlocked.Increment(ref _runErrorCount);
            Interlocked.Increment(ref _phaseErrorCount);
        }
    }

    public void IncrementTimeoutCount(long count = 1L)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (!_enabled)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            Interlocked.Increment(ref _runTimeoutCount);
            Interlocked.Increment(ref _phaseTimeoutCount);
        }
    }

    public void IncrementCancelCount(long count = 1L)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (!_enabled)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            Interlocked.Increment(ref _runCancelCount);
            Interlocked.Increment(ref _phaseCancelCount);
        }
    }

    public void UpdateLatency(double microseconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(microseconds);

        if (_latencies is null || !_enabled)
        {
            return;
        }

        if (_currentLatencyIndex < _latencies!.Length)
        {
            _latencies[_currentLatencyIndex++] = microseconds;
        }
    }

    #endregion IStatisticsCollector Implementation

    #region IStatisticsProvider Implementation

    public TimeSpan CollectingDuration => _loadRunStopwatch.Elapsed;

    public StatisticsSummary GetStatisticsSummary()
    {
        if (_disposed || _latencies is null)
        {
            throw new ObjectDisposedException(nameof(StatisticsService));
        }

        var count = _currentLatencyIndex;
        var temp = ArrayPool<double>.Shared.Rent(count);

        try
        {
            Array.Copy(_latencies, temp, count);
            Array.Sort(temp, 0, count);

            var p50 = PercentileCalculator.Calculate(temp, count, 50);
            var p95 = PercentileCalculator.Calculate(temp, count, 95);
            var p99 = PercentileCalculator.Calculate(temp, count, 99);
            var p999 = PercentileCalculator.Calculate(temp, count, 99.9);

            var slice = GetStatisticsSlice();

            var latencyLimit = (int)Math.Min(_phaseOperationsCount, _latenciesCapacity);

            var latencies = new LatencySummary
            {
                LatencyUnitsInSecond = 1_000_000, // microseconds
                Mean = temp.Take(latencyLimit).Average(),
                P50 = p50,
                P95 = p95,
                P99 = p99,
                P999 = p999
            };

            return new StatisticsSummary(slice, latencies);
        }
        finally
        {
            ArrayPool<double>.Shared.Return(temp);
        }
    }

    public StatisticsSlice GetStatisticsSlice()
    {
        return new StatisticsSlice
        {
            RunSessionId = _runSessionId,

            PhaseName = _currentPhaseName,
            PhaseTypeName = _currentPhaseTypeName,

            RunDuration = _loadRunStopwatch.Elapsed,
            PhaseDuration = _loadPhaseStopwatch.Elapsed,

            RunOperationsCount = Volatile.Read(ref _runOperationsCount),
            PhaseOperationsCount = Volatile.Read(ref _phaseOperationsCount),

            RunSuccessCount = Volatile.Read(ref _runSuccessCount),
            PhaseSuccessCount = Volatile.Read(ref _phaseSuccessCount),

            RunErrorCount = Volatile.Read(ref _runErrorCount),
            PhaseErrorCount = Volatile.Read(ref _phaseErrorCount),

            RunTimeoutCount = Volatile.Read(ref _runTimeoutCount),
            PhaseTimeoutCount = Volatile.Read(ref _phaseTimeoutCount),

            RunCancelCount = Volatile.Read(ref _runCancelCount),
            PhaseCancelCount = Volatile.Read(ref _phaseCancelCount)
        };
    }

    #endregion IStatisticsProvider Implementation

    #endregion IStatisticsService Implementation
}