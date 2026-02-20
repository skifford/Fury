using Fury.Framework.Generation;

namespace Fury.Tests.Infrastructure;

internal static class ModelFactory
{
    public static PulseGeneratorDynamicPulsesSettings CreatePulseGeneratorDynamicPulsesSettings(
        int from,
        int to,
        int steps,
        Func<double, double>? changingFunction = null)
    {
        return new PulseGeneratorDynamicPulsesSettings
        {
            Steps = steps,
            FromPulsesPerSecond = from,
            ToPulsesPerSecond = to,
            ChangingFunction = changingFunction ?? PulseGeneratorDynamicPulsesSettings.Linear(from, to)
        };
    }

    public static PulseGeneratorStartSettings CreatePulseGeneratorStartSettings(
        int pulsesPerSecond = 100,
        TimeSpan? duration = null,
        Func<ValueTask>? callback = null)
    {
        return new PulseGeneratorStartSettings
        {
            PulsesPerSecond = pulsesPerSecond,
            Duration = duration ?? TimeSpan.FromMilliseconds(100),
            OnPulseCallback = callback ?? new CallbackMock().Object
        };
    }
}