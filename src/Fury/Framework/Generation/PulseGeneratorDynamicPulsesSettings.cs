namespace Fury.Framework.Generation;

internal sealed record PulseGeneratorDynamicPulsesSettings
{
    public required int Steps
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public required int FromPulsesPerSecond
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public required int ToPulsesPerSecond
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    }

    public required Func<double, double> ChangingFunction
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }

    public static Func<double, double> Linear(int from, int to) => t => from + (to - from) * t;
}