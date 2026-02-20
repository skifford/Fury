namespace Fury.Framework.Logging;

internal static class LogTemplates
{
    // LoadRun
    public const string WelcomeToFury = "Welcome to Fury!";
    public const string LoadRunStarting = "LoadRun '{Name}' starting... ";
    public const string LoadRunCompleted = "LoadRun '{Name}' completed after '{Duration}'.";

    // LoadGenerator
    public const string LoadGenerationStarting = "Load generation starting ...";
    public const string LoadGenerationCompleted = "Load generation completed after '{Duration}'.";
    public const string LoadPhaseStarting = "Load phase '{TypeName}:{Name}' starting ...";
    public const string LoadPhaseCompleted = "Load phase '{TypeName}:{Name}' completed after '{Duration}'.";
    public const string LoadWorkersStarting = "Load workers ({WorkersCount}) starting ...";
    public const string LoadWorkersStarted = "Load workers ({WorkersCount}) started.";
    public const string LoadWorkersCompleted = "Load workers ({WorkersCount}) completed.";
    public const string StatisticsCalculationStarted = "Statistics calculation starting ...";
    public const string StatisticsCalculationCompleted = "Statistics calculation completed after '{Duration}'.";
}