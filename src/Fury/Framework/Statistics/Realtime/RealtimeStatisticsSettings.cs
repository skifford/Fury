namespace Fury.Framework.Statistics.Realtime;

internal sealed record RealtimeStatisticsSettings
{
    public const int DefaultRefreshPeriodSeconds = 10;

    public bool Enabled { get; init; }
    public TimeSpan RefreshPeriod { get; init; } = TimeSpan.FromSeconds(DefaultRefreshPeriodSeconds);
}