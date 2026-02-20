using Fury.Framework.Generation;

namespace Fury.Tests.UnitTests;

public sealed class PulseGeneratorDynamicPulsesSettingsTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Steps_NegativeOrZero_Should_ThrowArgumentOutOfRangeException(int steps)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorDynamicPulsesSettings
        {
            Steps = steps,
            FromPulsesPerSecond = 10,
            ToPulsesPerSecond = 20,
            ChangingFunction = _ => 10
        });

        Assert.Contains("must be a non-negative and non-zero value.", exception.Message);
    }

    [Theory]
    [InlineData(-1)]
    public void FromPulsesPerSecond_Negative_Should_ThrowArgumentOutOfRangeException(int from)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 5,
            FromPulsesPerSecond = from,
            ToPulsesPerSecond = 20,
            ChangingFunction = _ => 10
        });

        Assert.Contains("must be a non-negative value.", exception.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void ToPulsesPerSecond_NegativeOrZero_Should_ThrowArgumentOutOfRangeException(int to)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 5,
            FromPulsesPerSecond = 10,
            ToPulsesPerSecond = to,
            ChangingFunction = _ => 10
        });

        Assert.Contains("must be a non-negative and non-zero value.", exception.Message);
    }

    [Fact]
    public void ChangingFunction_Null_Should_ThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 5,
            FromPulsesPerSecond = 10,
            ToPulsesPerSecond = 20,
            ChangingFunction = null!
        });

        Assert.Contains("Value cannot be null. (Parameter 'value')", exception.Message);
    }

    [Theory]
    [InlineData(1, 10, 20)]
    [InlineData(5, 5, 15)]
    [InlineData(10, 1, 100)]
    public void ValidSettings_Should_InitializeCorrectly(int steps, int from, int to)
    {
        // Arrange
        Func<double, double> changingFunction = t => from + (to - from) * t;

        // Act
        var settings = new PulseGeneratorDynamicPulsesSettings
        {
            Steps = steps,
            FromPulsesPerSecond = from,
            ToPulsesPerSecond = to,
            ChangingFunction = changingFunction
        };

        // Assert
        Assert.Equal(steps, settings.Steps);
        Assert.Equal(from, settings.FromPulsesPerSecond);
        Assert.Equal(to, settings.ToPulsesPerSecond);
        Assert.Same(changingFunction, settings.ChangingFunction);
    }

    [Fact]
    public void ChangingFunction_Should_BeAppliedCorrectly()
    {
        // Arrange
        var settings = new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 3,
            FromPulsesPerSecond = 10,
            ToPulsesPerSecond = 40,
            ChangingFunction = t => 10 + 30 * t // Линейная функция
        };

        // Act & Assert
        Assert.Equal(10.0, settings.ChangingFunction(0.0)); // Начало: 10 PPS
        Assert.Equal(25.0, settings.ChangingFunction(0.5)); // Середина: 25 PPS
        Assert.Equal(40.0, settings.ChangingFunction(1.0)); // Конец: 40 PPS
    }

    [Fact]
    public void LinearFunction_Should_GenerateCorrectValues()
    {
        // Arrange
        const int from = 5;
        const int to = 25;
        var linearFunction = PulseGeneratorDynamicPulsesSettings.Linear(from, to);

        // Act & Assert
        Assert.Equal(5.0, linearFunction(0.0)); // Начало: от
        Assert.Equal(15.0, linearFunction(0.5)); // Середина
        Assert.Equal(25.0, linearFunction(1.0)); // Конец: до
    }

    [Fact]
    public void LinearFunction_WithSameFromAndTo_Should_BeConstant()
    {
        // Arrange
        const int constant = 15;
        var linearFunction = PulseGeneratorDynamicPulsesSettings.Linear(constant, constant);

        // Act & Assert
        Assert.Equal(constant, linearFunction(0.0));
        Assert.Equal(constant, linearFunction(0.5));
        Assert.Equal(constant, linearFunction(1.0));
    }

    [Fact]
    public void LinearFunction_DescendingRange_Should_Work()
    {
        // Arrange
        const int from = 30;
        const int to = 10;
        var linearFunction = PulseGeneratorDynamicPulsesSettings.Linear(from, to);

        // Act & Assert
        Assert.Equal(30.0, linearFunction(0.0)); // Начало: 30 PPS
        Assert.Equal(20.0, linearFunction(0.5)); // Середина: 20 PPS
        Assert.Equal(10.0, linearFunction(1.0)); // Конец: 10 PPS
    }
}