namespace Fury.Framework.Logging;

internal static class LogEventIds
{
    // LoadRun
    public const int WelcomeToFury = 1001;
    public const int LoadRunStarting = 1002;
    public const int LoadRunCompleted = 1003;

    // LoadGenerator
    public const int LoadGenerationStarting = 2011;
    public const int LoadGenerationCompleted = 2012;
    public const int LoadPhaseStarting = 2013;
    public const int LoadPhaseCompleted = 2014;
    public const int LoadWorkersStarting = 2015;
    public const int LoadWorkersStarted = 2016;
    public const int LoadWorkersCompleted = 2017;
    public const int StatisticsCalculationStarted = 2018;
    public const int StatisticsCalculationCompleted = 2019;
}