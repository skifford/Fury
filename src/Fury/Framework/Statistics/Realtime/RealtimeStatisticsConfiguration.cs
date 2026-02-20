namespace Fury.Framework.Statistics.Realtime;

internal sealed record RealtimeStatisticsConfiguration
{
    public required RealtimeStatisticsSettings Settings { get; init; }
    public required IReadOnlyCollection<Type> Handlers { get; init; }
}