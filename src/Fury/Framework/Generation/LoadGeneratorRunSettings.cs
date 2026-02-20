using Fury.Framework.Statistics.Realtime;

namespace Fury.Framework.Generation;

internal sealed record LoadGeneratorRunSettings
{
    public required Guid RunSessionId { get; init; }
    public required int WorkerCount { get; init; }
    public required LoadProfile LoadProfile { get; init; }
    public required RealtimeStatisticsSettings RealtimeStatistics { get; init; } = new();
}