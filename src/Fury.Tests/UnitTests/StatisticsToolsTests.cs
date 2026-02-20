using Fury.Framework.Statistics;

namespace Fury.Tests.UnitTests;

public sealed class StatisticsToolsTests
{
    [Fact]
    public void CalculateRate_WithPositiveValues_Should_ReturnCorrectResult()
    {
        // Arrange
        const double numerator = 100;
        const double denominator = 10;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(10.0, result);
    }

    [Fact]
    public void CalculateRate_WithZeroDenominator_Should_ReturnZero()
    {
        // Arrange
        const double numerator = 100;
        const double denominator = 0;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithZeroNumerator_Should_ReturnZero()
    {
        // Arrange
        const double numerator = 0;
        const double denominator = 10;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithBothZero_Should_ReturnZero()
    {
        // Arrange
        const double numerator = 0;
        const double denominator = 0;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithDecimalValues_Should_ReturnPreciseResult()
    {
        // Arrange
        const double numerator = 75;
        const double denominator = 4;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(18.75, result);
    }

    [Fact]
    public void CalculateRate_WithLargeNumbers_Should_NotOverflow()
    {
        // Arrange
        const double numerator = double.MaxValue / 10; // Большое, но не максимальное число
        const double denominator = 2;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.True(result > 0);
        Assert.False(double.IsInfinity(result));
        Assert.False(double.IsNaN(result));
    }

    [Fact]
    public void CalculateRate_WithSmallDecimalValues_Should_MaintainPrecision()
    {
        // Arrange
        const double numerator = 0.001;
        const double denominator = 0.1;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.01, result);
    }

    [Theory]
    [InlineData(10, 2, 5.0)]
    [InlineData(0, 5, 0.0)]
    [InlineData(15, 3, 5.0)]
    [InlineData(7, 2, 3.5)]
    [InlineData(1, 100, 0.01)]
    public void CalculateRate_Parameterized_Should_ReturnExpectedResults(
        double numerator,
        double denominator,
        double expected)
    {
        // Arrange

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateRate_WithNegativeValues_Should_HandleCorrectly()
    {
        // Arrange & Act

        var positiveResult = StatisticsTools.CalculateRate(10, -2);
        var negativeResult = StatisticsTools.CalculateRate(-10, 2);
        var bothNegative = StatisticsTools.CalculateRate(-10, -2);

        // Assert
        Assert.Equal(-5.0, positiveResult);
        Assert.Equal(-5.0, negativeResult);
        Assert.Equal(5.0, bothNegative);
    }

    [Fact]
    public void CalculateRate_WithDoubleNaNInNumerator_Should_ReturnZero()
    {
        // Arrange
        const double numerator = double.NaN;
        const double denominator = 5;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithDoubleNaNInDenominator_Should_ReturnZero()
    {
        // Arrange
        const double numerator = 5;
        const double denominator = double.NaN;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithInfinityInDenominator_ShouldReturnZero()
    {
        // Arrange
        const double numerator = 100;
        const double denominator = double.PositiveInfinity;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }

    [Fact]
    public void CalculateRate_WithInfinityInNumerator_ShouldReturnZero()
    {
        // Arrange
        const double numerator = double.PositiveInfinity;
        const double denominator = 100;

        // Act
        var result = StatisticsTools.CalculateRate(numerator, denominator);

        // Assert
        Assert.Equal(0.0, result);
    }
}