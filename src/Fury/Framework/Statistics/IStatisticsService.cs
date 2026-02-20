namespace Fury.Framework.Statistics;

internal interface IStatisticsService : IStatisticsCollector, IStatisticsProvider, IDisposable
{
    void StartCollecting(Guid runSessionId);
    void StopCollecting();
    void StartPhaseCollecting(LoadPhase phase);
    void StopPhaseCollecting();
}