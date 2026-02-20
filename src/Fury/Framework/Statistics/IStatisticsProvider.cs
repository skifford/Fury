using Fury.Framework.Statistics.Models;

namespace Fury.Framework.Statistics;

internal interface IStatisticsProvider
{
    TimeSpan CollectingDuration { get; }
    StatisticsSummary GetStatisticsSummary();
    StatisticsSlice GetStatisticsSlice();
}