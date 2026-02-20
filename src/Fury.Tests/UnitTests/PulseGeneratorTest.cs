using System.Diagnostics;
using Fury.Framework.Generation;
using Fury.Tests.Infrastructure;
using Moq;
using Range = Moq.Range;

namespace Fury.Tests.UnitTests;

public sealed class PulseGeneratorTests
{
    private readonly CancellationTokenSource _cts = new();
    private readonly PulseGenerator _generator = new();

    [Fact]
    public async Task StartAsync_Should_RunCallbackAtSpecifiedRate()
    {
        // Arrange
        var callbackMock = new CallbackMock();
        var settings = ModelFactory.CreatePulseGeneratorStartSettings(callback: callbackMock.Object);

        // Act
        await _generator.StartAsync(settings, _cts.Token);

        // Assert
        callbackMock.Mock.Verify(callback => callback.Invoke(), Times.Between(9, 11, Range.Inclusive));
    }

    [Fact]
    public async Task StartAsync_WithDynamicSettings_Should_ChangePulseRateOverSteps()
    {
        // Arrange
        const int fromPulses = 100;
        const int toPulses = 1000;
        const int steps = 2;

        var duration = TimeSpan.FromMilliseconds(200);
        var callbackMock = new CallbackMock();

        var settings = ModelFactory.CreatePulseGeneratorStartSettings(toPulses, duration, callbackMock.Object);
        settings.DynamicSettings = ModelFactory.CreatePulseGeneratorDynamicPulsesSettings(fromPulses, toPulses, steps);

        // Act
        await _generator.StartAsync(settings, _cts.Token);

        // Assert
        callbackMock.Mock.Verify(callback => callback.Invoke(), Times.Between(130, 170, Range.Inclusive));
    }

    [Fact]
    public async Task StopAsync_Should_CancelRunningTask()
    {
        // Arrange
        var callbackMock = new CallbackMock();
        var settings = ModelFactory.CreatePulseGeneratorStartSettings(callback: callbackMock.Object);

        // Act & Assert
        await _generator.StartAsync(settings, _cts.Token);
        VerifyCallbackCount();

        await _generator.StopAsync();
        VerifyCallbackCount();

        return;

        void VerifyCallbackCount()
        {
            callbackMock.Mock.Verify(callback => callback.Invoke(), Times.Between(1, 11, Range.Inclusive));
        }
    }

    [Fact]
    public void StartAsync_Twice_Should_ReturnSameTask()
    {
        // Arrange
        var settings = ModelFactory.CreatePulseGeneratorStartSettings();

        // Act
        var firstTask = _generator.StartAsync(settings, _cts.Token);
        var secondTask = _generator.StartAsync(settings, _cts.Token);

        // Assert
        Assert.Same(firstTask, secondTask);
    }

    [Fact]
    public async Task StartAsync_CancellationToken_Should_StopGenerator()
    {
        // Arrange
        var callbackMock = new CallbackMock();
        var settings = ModelFactory.CreatePulseGeneratorStartSettings(callback: callbackMock.Object);

        var cts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
        cts.CancelAfter(TimeSpan.FromMilliseconds(50));

        // Act & Assert
        await _generator.StartAsync(settings, cts.Token);
        VerifyCallbackCount();

        await Task.Delay(100, _cts.Token);
        VerifyCallbackCount();

        return;

        void VerifyCallbackCount()
        {
            callbackMock.Mock.Verify(callback => callback.Invoke(), Times.Between(1, 10, Range.Inclusive));
        }
    }

    [Fact]
    public async Task StartAsync_VeryHighPulsesPerSecond_ShouldNot_Crash()
    {
        // Arrange
        var toPulses = (int)Stopwatch.Frequency - 1;
        var duration = TimeSpan.FromMilliseconds(50);
        var settings = ModelFactory.CreatePulseGeneratorStartSettings(toPulses, duration);

        // Act & Assert
        var exception = await Record.ExceptionAsync(() => _generator.StartAsync(settings, _cts.Token));
        Assert.Null(exception);
    }
}