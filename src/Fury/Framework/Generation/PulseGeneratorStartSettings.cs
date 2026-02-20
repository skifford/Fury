using System.Diagnostics;

namespace Fury.Framework.Generation;

internal sealed record PulseGeneratorStartSettings
{
    public int PulsesPerSecond
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(value, Stopwatch.Frequency);
            field = value;
        }
    }

    public TimeSpan Duration
    {
        get;
        init
        {
            if (value == TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(Duration));
            }

            field = value;
        }
    }

    public required Func<ValueTask> OnPulseCallback
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }

    public PulseGeneratorDynamicPulsesSettings? DynamicSettings
    {
        get;
        set
        {
            if (value is not null && value.ToPulsesPerSecond != PulsesPerSecond)
            {
                throw new ArgumentOutOfRangeException(nameof(DynamicSettings.ToPulsesPerSecond));
            }

            field = value;
        }
    }
}