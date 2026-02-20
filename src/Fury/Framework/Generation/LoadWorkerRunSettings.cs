namespace Fury.Framework.Generation;

internal sealed record LoadWorkerRunSettings
{
    public required TimeSpan Duration { get; init; }
    public required int InitialOps { get; init; }
    public required int TargetOps { get; init; }
    public required int StepsCount { get; init; }
    public required bool CollectStatistics { get; init; }
}