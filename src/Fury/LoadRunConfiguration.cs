using Fury.Framework.Operations;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.Logging;

namespace Fury;

internal sealed class LoadRunConfiguration
{
    public IBehaviorProfilesRegistrar BehaviorProfilesRegistrar { get; } = new BehaviorProfilesRegistrar();

    public required LoadProfile LoadProfile { get; set; }

    public required string Name { get; set; }

    public int WorkersCount { get; set; }

    public LogLevel LogLevel { get; set; }

    public RealtimeStatisticsConfiguration? RealtimeStatisticsConfiguration { get; set; }

    public static LoadRunConfiguration Default()
    {
        return new LoadRunConfiguration
        {
            LoadProfile = null!,
            Name = "FuryDefaultTestRun",
            WorkersCount = 1,
            LogLevel = LogLevel.Information,
        };
    }

    public void Validate()
    {
        if (LoadProfile is null)
        {
            throw new ArgumentException("Load profile is not registered.");
        }

        if (BehaviorProfilesRegistrar.RegisteredProfilesCount == 0 ||
            BehaviorProfilesRegistrar.RegisteredOperationsCount == 0)
        {
            throw new ArgumentException("Behavior profiles are not registered or have no operations.");
        }
    }
}