using Fury.Framework.Statistics.Models;
using Fury.Framework.Statistics.Realtime;

namespace Fury.Tests.Infrastructure;

internal sealed class TestRealtimeStatisticsHandler : IRealtimeStatisticsHandler
{
    public IReadOnlyList<StatisticsSlice> Slices { get; private set; } = new List<StatisticsSlice>();

    public Task HandleAsync(StatisticsSlice slice, CancellationToken cancellationToken)
    {
        ((List<StatisticsSlice>)Slices).Add(slice);
        return Task.CompletedTask;
    }
}