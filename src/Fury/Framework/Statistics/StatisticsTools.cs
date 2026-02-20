namespace Fury.Framework.Statistics;

internal static class StatisticsTools
{
    public static double CalculateRate(double numerator, double denominator)
    {
        if (denominator == 0 || double.IsNaN(denominator) || double.IsInfinity(denominator))
        {
            return 0;
        }

        if (double.IsNaN(numerator) || double.IsInfinity(numerator))
        {
            return 0;
        }

        return numerator / denominator;
    }
}