using Fury.Framework.Statistics.Models;

namespace Fury.Framework.Statistics.Realtime;

internal interface IRealtimeStatisticsService
{
    void RegisterHandlers(IEnumerable<IRealtimeStatisticsHandler> handlers);
    Task PushSliceAsync(StatisticsSlice slice, CancellationToken cancellationToken);
}