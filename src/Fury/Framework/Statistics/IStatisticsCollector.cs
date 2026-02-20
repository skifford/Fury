namespace Fury.Framework.Statistics;

internal interface IStatisticsCollector
{
    void EnableCollecting();
    void DisableCollecting();
    void IncrementOperationCounts(long count = 1L);
    void IncrementSuccessCount(long count = 1L);
    void IncrementErrorCount(long count = 1L);
    void IncrementTimeoutCount(long count = 1L);
    void IncrementCancelCount(long count = 1L);
    void UpdateLatency(double microseconds);
}