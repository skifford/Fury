using Fury.Framework.Statistics.Models;

namespace Fury.Framework.Statistics.Realtime;

internal sealed class RealtimeStatisticsService : IRealtimeStatisticsService
{
    private readonly HashSet<IRealtimeStatisticsHandler> _handlers = [];

    public void RegisterHandlers(IEnumerable<IRealtimeStatisticsHandler> handlers)
    {
        _handlers.UnionWith(handlers);
    }

    public Task PushSliceAsync(StatisticsSlice slice, CancellationToken cancellationToken)
    {
        return Task.WhenAll(_handlers.Select(handler => handler.HandleAsync(slice, cancellationToken)));
    }
}