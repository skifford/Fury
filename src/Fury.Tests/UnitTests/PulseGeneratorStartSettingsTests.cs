using System.Diagnostics;
using Fury.Framework.Generation;

namespace Fury.Tests.UnitTests;

public sealed class PulseGeneratorStartSettingsTests
{
    [Fact]
    public void PulsesPerSecond_Zero_Should_ThrowArgumentOutOfRangeException()
    {
        // Arrange 

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 0,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = () => ValueTask.CompletedTask
        });

        Assert.Contains("must be a non-negative and non-zero value.", exception.Message);
    }

    [Fact]
    public void PulsesPerSecond_Negative_Should_ThrowArgumentOutOfRangeException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = -5,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = () => ValueTask.CompletedTask
        });

        Assert.Contains("must be a non-negative and non-zero value.", exception.Message);
    }

    [Fact]
    public void PulsesPerSecond_GreaterThanStopwatchFrequency_Should_ThrowArgumentOutOfRangeException()
    {
        // Arrange
        var tooHigh = Stopwatch.Frequency + 1;

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = (int)tooHigh,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = () => ValueTask.CompletedTask
        });

        Assert.Contains(
            $"value ('{Stopwatch.Frequency + 1}') must be less than '{Stopwatch.Frequency}'.",
            exception.Message);
    }

    [Fact]
    public void Duration_Zero_Should_ThrowArgumentOutOfRangeException()
    {
        // Arrange 

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 10,
            Duration = TimeSpan.Zero,
            OnPulseCallback = () => ValueTask.CompletedTask
        });

        Assert.Equal(nameof(PulseGeneratorStartSettings.Duration), exception.ParamName);
    }

    [Fact]
    public void OnPulseCallback_Null_Should_ThrowArgumentNullException()
    {
        // Arrange 

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 10,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = null!
        });

        Assert.Contains("Value cannot be null. (Parameter 'value')", exception.Message);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(1000)]
    public void Valid_PulsesPerSecond_Should_InitializeCorrectly(int validPulses)
    {
        // Arrange 

        // Act
        var settings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = validPulses,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = () => ValueTask.CompletedTask
        };

        // Assert
        Assert.Equal(validPulses, settings.PulsesPerSecond);
    }

    [Fact]
    public void Valid_Duration_Should_Initialize_Correctly()
    {
        // Arrange
        var duration = TimeSpan.FromMilliseconds(500);

        // Act
        var settings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 10,
            Duration = duration,
            OnPulseCallback = () => ValueTask.CompletedTask
        };

        // Assert
        Assert.Equal(duration, settings.Duration);
    }

    [Fact]
    public void DynamicSettings_With_Mismatching_ToPulsesPerSecond_Should_Throw()
    {
        // Arrange
        var dynamicSettings = new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 5,
            FromPulsesPerSecond = 5,
            ToPulsesPerSecond = 20, // Не совпадает с PulsesPerSecond
            ChangingFunction = _ => 10
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 15, // Не равно ToPulsesPerSecond=20
            Duration = TimeSpan.FromSeconds(5),
            OnPulseCallback = () => ValueTask.CompletedTask,
            DynamicSettings = dynamicSettings
        });

        Assert.Equal(nameof(PulseGeneratorDynamicPulsesSettings.ToPulsesPerSecond), exception.ParamName);
    }

    [Fact]
    public void DynamicSettings_With_Matching_ToPulsesPerSecond_Should_Initialize_Correctly()
    {
        // Arrange
        var dynamicSettings = new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 5,
            FromPulsesPerSecond = 5,
            ToPulsesPerSecond = 15,
            ChangingFunction = _ => 10
        };

        // Act
        var settings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 15, // Совпадает с ToPulsesPerSecond
            Duration = TimeSpan.FromSeconds(5),
            OnPulseCallback = () => ValueTask.CompletedTask,
            DynamicSettings = dynamicSettings
        };

        // Assert
        Assert.NotNull(settings.DynamicSettings);
        Assert.Same(dynamicSettings, settings.DynamicSettings);
    }

    [Fact]
    public void DynamicSettings_Null_Should_Not_Throw()
    {
        // Arrange

        // Act
        var settings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 10,
            Duration = TimeSpan.FromSeconds(1),
            OnPulseCallback = () => ValueTask.CompletedTask,
            DynamicSettings = null
        };

        // Assert
        Assert.Null(settings.DynamicSettings);
    }

    [Fact]
    public void All_Valid_Properties_Should_Create_Settings_Successfully()
    {
        // Arrange
        var dynamicSettings = new PulseGeneratorDynamicPulsesSettings
        {
            Steps = 3,
            FromPulsesPerSecond = 5,
            ToPulsesPerSecond = 10,
            ChangingFunction = t => 5 + 5 * t
        };

        var callback = () => ValueTask.CompletedTask;

        // Act
        var settings = new PulseGeneratorStartSettings
        {
            PulsesPerSecond = 10, // Совпадает с ToPulsesPerSecond
            Duration = TimeSpan.FromSeconds(2),
            OnPulseCallback = callback,
            DynamicSettings = dynamicSettings
        };

        // Assert
        Assert.Equal(10, settings.PulsesPerSecond);
        Assert.Equal(TimeSpan.FromSeconds(2), settings.Duration);
        Assert.Same(callback, settings.OnPulseCallback);
        Assert.Same(dynamicSettings, settings.DynamicSettings);
    }
}