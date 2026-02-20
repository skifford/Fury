using Fury.Framework.Generation;
using Microsoft.Extensions.Logging;

namespace Fury.Framework.Logging;

internal static partial class LoadGeneratorLoggerExtensions
{
    [LoggerMessage(
        eventId: LogEventIds.LoadGenerationStarting,
        level: LogLevel.Information,
        message: LogTemplates.LoadGenerationStarting)]
    public static partial void LoadGenerationStarting(this ILogger<ILoadGenerator> logger);

    [LoggerMessage(
        eventId: LogEventIds.LoadGenerationCompleted,
        level: LogLevel.Information,
        message: LogTemplates.LoadGenerationCompleted)]
    public static partial void LoadGenerationCompleted(this ILogger<ILoadGenerator> logger,
        TimeSpan duration);

    [LoggerMessage(
        eventId: LogEventIds.LoadPhaseStarting,
        level: LogLevel.Information,
        message: LogTemplates.LoadPhaseStarting)]
    public static partial void LoadPhaseStarting(this ILogger<ILoadGenerator> logger,
        string typeName,
        string name);

    [LoggerMessage(
        eventId: LogEventIds.LoadPhaseCompleted,
        level: LogLevel.Information,
        message: LogTemplates.LoadPhaseCompleted)]
    public static partial void LoadPhaseCompleted(this ILogger<ILoadGenerator> logger,
        string typeName,
        string name,
        TimeSpan duration);

    [LoggerMessage(
        eventId: LogEventIds.LoadWorkersStarting,
        level: LogLevel.Debug,
        message: LogTemplates.LoadWorkersStarting)]
    public static partial void LoadWorkersStarting(this ILogger<ILoadGenerator> logger,
        int workersCount);

    [LoggerMessage(
        eventId: LogEventIds.LoadWorkersStarted,
        level: LogLevel.Debug,
        message: LogTemplates.LoadWorkersStarted)]
    public static partial void LoadWorkersStarted(this ILogger<ILoadGenerator> logger,
        int workersCount);

    [LoggerMessage(
        eventId: LogEventIds.LoadWorkersCompleted,
        level: LogLevel.Debug,
        message: LogTemplates.LoadWorkersCompleted)]
    public static partial void LoadWorkersCompleted(this ILogger<ILoadGenerator> logger,
        int workersCount);

    [LoggerMessage(
        eventId: LogEventIds.StatisticsCalculationStarted,
        level: LogLevel.Debug,
        message: LogTemplates.StatisticsCalculationStarted)]
    public static partial void StatisticsCalculationStarted(this ILogger<ILoadGenerator> logger);

    [LoggerMessage(
        eventId: LogEventIds.StatisticsCalculationCompleted,
        level: LogLevel.Debug,
        message: LogTemplates.StatisticsCalculationCompleted)]
    public static partial void StatisticsCalculationCompleted(this ILogger<ILoadGenerator> logger,
        TimeSpan duration);
}