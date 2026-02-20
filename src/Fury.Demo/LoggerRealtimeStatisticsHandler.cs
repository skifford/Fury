using Fury.Framework.Statistics.Models;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.Logging;

namespace Fury.Demo;

internal sealed class LoggerRealtimeStatisticsHandler(
    ILogger<LoggerRealtimeStatisticsHandler> logger) : IRealtimeStatisticsHandler
{
    public Task HandleAsync(StatisticsSlice slice, CancellationToken cancellationToken)
    {
        logger.LogInformation(new RatedStatisticsSlice(slice).ToString());
        return Task.CompletedTask;
    }
}