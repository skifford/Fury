using Fury.Framework.Statistics;

namespace Fury.Tests.UnitTests;

public sealed class PercentileCalculatorTests
{
    [Fact]
    public void Calculate_WithEmptyArray_Should_ReturnZero()
    {
        // Arrange
        double[] array = [];
        const int length = 0;
        const double percentile = 95;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void Calculate_WithLengthZero_Should_ReturnZero()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0];
        const int length = 0;
        const double percentile = 50;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void Calculate_WithNaNPercentile_Should_TreatAsZero()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0, 5.0];
        const int length = 5;
        const double percentile = double.NaN;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(1.0, result);
    }

    [Fact]
    public void Calculate_P50_ForOddLengthArray_Should_ReturnMedian()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0, 5.0];
        const int length = 5;
        const double percentile = 50;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(3.0, result);
    }

    [Fact]
    public void Calculate_P50_ForEvenLengthArray_Should_Interpolate()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0];
        const int length = 4;
        const double percentile = 50;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(2.5, result);
    }

    [Fact]
    public void Calculate_P95_ForSmallArray_Should_HandleUpperIndexBounds()
    {
        // Arrange
        double[] array = [10.0, 20.0, 30.0];
        const int length = 3;
        const double percentile = 95;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 0.95 * (3-1) = 1.9
        // lowerIndex = 1, upperIndex = 2
        // weight = 0.9
        // result = 20 + (30 - 20) * 0.9 = 29
        Assert.Equal(29.0, result);
    }

    [Theory]
    [InlineData(new[] { 1.0 }, 1, 50, 1.0)]
    [InlineData(new[] { 1.0, 2.0 }, 2, 0, 1.0)]
    [InlineData(new[] { 1.0, 2.0 }, 2, 100, 2.0)]
    [InlineData(new[] { 1.0, 2.0, 3.0 }, 3, 25, 1.5)]
    [InlineData(new[] { 1.0, 2.0, 3.0, 4.0 }, 4, 75, 3.25)]
    public void Calculate_Parameterized_Should_ReturnExpectedResults(
        double[] array,
        int length,
        double percentile,
        double expected)
    {
        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculate_P0_Should_ReturnFirstElement()
    {
        // Arrange
        double[] array = [5.0, 10.0, 15.0, 20.0];
        const int length = 4;
        const double percentile = 0;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(5.0, result);
    }

    [Fact]
    public void Calculate_P100_Should_ReturnLastElement()
    {
        // Arrange
        double[] array = [5.0, 10.0, 15.0, 20.0];
        const int length = 4;
        const double percentile = 100;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(20.0, result);
    }

    [Fact]
    public void Calculate_WithInfinityInArray_Should_HandleCorrectly()
    {
        // Arrange
        double[] array = [1.0, double.PositiveInfinity, 3.0];
        const int length = 3;
        const double percentile = 50;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void Calculate_WithNegativeValues_Should_WorkCorrectly()
    {
        // Arrange
        double[] array = [-10.0, -5.0, 0.0, 5.0, 10.0];
        const int length = 5;
        const double percentile = 75;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 0.75 * (5-1) = 3.0
        // lowerIndex = 3, upperIndex = 3
        // result = array[3] = 5.0
        Assert.Equal(5.0, result);
    }

    [Fact]
    public void Calculate_WithDuplicateValues_Should_HandleCorrectly()
    {
        // Arrange
        double[] array = [1.0, 1.0, 1.0, 2.0, 2.0];
        const int length = 5;
        const double percentile = 60;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 0.6 * (5-1) = 2.4
        // lowerIndex = 2, upperIndex = 3
        // weight = 0.4
        // result = 1 + (2 - 1) * 0.4 = 1.4
        Assert.Equal(1.4, result);
    }

    [Fact]
    public void Calculate_P25_ForFourElements_Should_InterpolateCorrectly()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0];
        const int length = 4;
        const double percentile = 25;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 0.25 * (4-1) = 0.75
        // lowerIndex = 0, upperIndex = 1
        // weight = 0.75
        // result = 1 + (2 - 1) * 0.75 = 1.75
        Assert.Equal(1.75, result);
    }

    [Fact]
    public void Calculate_P75_ForFourElements_Should_InterpolateCorrectly()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0];
        const int length = 4;
        const double percentile = 75;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 0.75 * (4-1) = 2.25
        // lowerIndex = 2, upperIndex = 3
        // weight = 0.25
        // result = 3 + (4 - 3) * 0.25 = 3.25
        Assert.Equal(3.25, result);
    }

    [Fact]
    public void Calculate_PercentileGreaterThan100_Should_BeHandled()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0, 5.0];
        const int length = 5;
        const double percentile = 150;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        // rank = 1.5 * (5-1) = 6.0
        // lowerIndex = 6 (вне массива), upperIndex = 6
        // upper = lower (т.к. upperIndex >= length)
        // result = lower + 0 = array[4] = 5.0
        Assert.Equal(5.0, result);
    }

    [Fact]
    public void Calculate_PercentileNegative_Should_BeHandled()
    {
        // Arrange
        double[] array = [1.0, 2.0, 3.0, 4.0, 5.0];
        const int length = 5;
        const double percentile = -10;

        // Act
        var result = PercentileCalculator.Calculate(array, length, percentile);

        // Assert
        Assert.Equal(1.0, result);
    }

    [Fact]
    public void Calculate_SingleElementArray_Should_AlwaysReturnThatElement()
    {
        // Arrange
        double[] array = [42.0];
        const int length = 1;

        // Act & Assert
        foreach (var percentile in new[] { 0, 25, 50, 75, 100, 150, -10 })
        {
            var result = PercentileCalculator.Calculate(array, length, percentile);
            Assert.Equal(42.0, result, 10);
        }
    }
}