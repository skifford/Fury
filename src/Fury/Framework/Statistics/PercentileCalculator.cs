namespace Fury.Framework.Statistics;

internal static class PercentileCalculator
{
    public static double Calculate(double[] sortedArray, int length, double percentile)
    {
        if (length == 0 || sortedArray.Length == 0)
        {
            return 0;
        }

        if (double.IsNaN(percentile) || double.IsInfinity(percentile) || percentile < 0)
        {
            percentile = 0;
        }

        if (percentile > 100.0)
        {
            percentile = 100.0;
        }

        var rank = percentile / 100.0 * (length - 1);
        var lowerIndex = (int)Math.Floor(rank);
        var upperIndex = (int)Math.Ceiling(rank);
        var weight = rank - lowerIndex;

        var lower = lowerIndex < 0
            ? 0
            : sortedArray[lowerIndex];

        var upper = upperIndex >= length
            ? lower
            : sortedArray[upperIndex];

        var result = lower + (upper - lower) * weight;

        return double.IsInfinity(result) || double.IsNaN(result)
            ? 0
            : result;
    }
}