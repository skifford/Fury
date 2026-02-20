using Microsoft.Extensions.Logging;

namespace Fury.Framework.Logging;

internal static partial class LoadRunLoggerExtensions
{
    [LoggerMessage(
        eventId: LogEventIds.WelcomeToFury,
        level: LogLevel.Information,
        message: LogTemplates.WelcomeToFury)]
    public static partial void WelcomeToFury(this ILogger<LoadRun> logger);

    [LoggerMessage(
        eventId: LogEventIds.LoadRunStarting,
        level: LogLevel.Information,
        message: LogTemplates.LoadRunStarting)]
    public static partial void LoadRunStarting(this ILogger<LoadRun> logger, string name);

    [LoggerMessage(
        eventId: LogEventIds.LoadRunCompleted,
        level: LogLevel.Information,
        message: LogTemplates.LoadRunCompleted)]
    public static partial void LoadRunCompleted(this ILogger<LoadRun> logger,
        string name,
        TimeSpan duration);
}