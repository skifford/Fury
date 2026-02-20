using Fury.Tests.Infrastructure;
using Fury.Tests.Infrastructure.Operations;

namespace Fury.Tests.IntegrationTests;

public sealed class RateStatisticsTests : BaseTest
{
    [Theory]
    [InlineData("Success", 1, 0, 0, 0)]
    [InlineData("Error", 0, 1, 0, 0)]
    [InlineData("Timeout", 0, 0, 1, 0)]
    [InlineData("Cancel", 0, 0, 0, 1)]
    public async Task FlatPhase_SingleTypeOperationResult_ExpectedStatistics(
        string operation,
        double successRate,
        double errorRate,
        double timeoutRate,
        double cancelRate)
    {
        // Arrange
        const int targetOps = 100;

        var behaviorProfile = new TestBehaviorProfile();
        switch (operation)
        {
            case "Success":
                behaviorProfile.AddOperation<TestSuccessOperation>();
                break;
            case "Error":
                behaviorProfile.AddOperation<TestErrorOperation>();
                break;
            case "Timeout":
                behaviorProfile.AddOperation<TestTimeoutOperation>();
                break;
            case "Cancel":
                behaviorProfile.AddOperation<TestCancelledOperation>();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation);
        }

        var loadProfile = new LoadProfileBuilder()
            .AddFlatPhase(duration: TimeSpan.FromMilliseconds(50), targetOps: targetOps)
            .Build();

        var loadRun = new LoadRunBuilder()
            .WithBehaviorProfiles(behaviorProfile)
            .WithLoadProfile(loadProfile)
            .Build();

        // Act
        var result = await loadRun.RunAsync(Lifetime.Token);

        // Assert
        Assert.Single(result.Phases);
        Assert.Equal(targetOps, result.Phases[0].TargetOps);
        Assert.Equal(successRate, result.Phases[0].SuccessRate);
        Assert.Equal(errorRate, result.Phases[0].ErrorRate);
        Assert.Equal(timeoutRate, result.Phases[0].TimeoutRate);
        Assert.Equal(cancelRate, result.Phases[0].CancelRate);
    }

    [Fact]
    public async Task FlatPhase_MultipleTypeOperationResult_ExpectedStatistics()
    {
        // Arrange
        const int targetOps = 100;
        const double successRate = 0.25;
        const double errorRate = 0.25;
        const double timeoutRate = 0.25;
        const double cancelRate = 0.25;

        var behaviorProfile = new TestBehaviorProfile()
            .AddOperation<TestSuccessOperation>()
            .AddOperation<TestErrorOperation>()
            .AddOperation<TestTimeoutOperation>()
            .AddOperation<TestCancelledOperation>();

        var loadProfile = new LoadProfileBuilder()
            .AddFlatPhase(duration: TimeSpan.FromMilliseconds(200), targetOps: targetOps)
            .Build();

        var loadRun = new LoadRunBuilder()
            .WithBehaviorProfiles(behaviorProfile)
            .WithLoadProfile(loadProfile)
            .Build();

        // Act
        var result = await loadRun.RunAsync(Lifetime.Token);

        // Assert
        const double measurementError = 0.000001;
        Assert.Single(result.Phases);
        Assert.Equal(targetOps, result.Phases[0].TargetOps);
        Assert.True(successRate - result.Phases[0].SuccessRate <= measurementError);
        Assert.True(errorRate - result.Phases[0].ErrorRate <= measurementError);
        Assert.True(timeoutRate - result.Phases[0].TimeoutRate <= measurementError);
        Assert.True(cancelRate - result.Phases[0].CancelRate <= measurementError);
    }

    [Theory]
    [InlineData("up")]
    [InlineData("down")]
    public async Task RampUpPhase_MultipleTypeOperationResult_ExpectedStatistics(string direction)
    {
        // Arrange
        const int targetOps = 100;
        const double successRate = 0.25;
        const double errorRate = 0.25;
        const double timeoutRate = 0.25;
        const double cancelRate = 0.25;

        var behaviorProfile = new TestBehaviorProfile()
            .AddOperation<TestSuccessOperation>()
            .AddOperation<TestErrorOperation>()
            .AddOperation<TestTimeoutOperation>()
            .AddOperation<TestCancelledOperation>();

        var duration = TimeSpan.FromMilliseconds(400);
        const int stepsCount = 10;

        var loadProfileBuilder = new LoadProfileBuilder();
        switch (direction)
        {
            case "up":
                loadProfileBuilder.AddRampUpPhase(duration, targetOps, stepsCount);
                break;
            case "down":
                // RampDown не может быть первой фазой
                loadProfileBuilder.AddWarmupPhase(TimeSpan.FromMilliseconds(10), 1);
                loadProfileBuilder.AddRampDownPhase(duration, targetOps, stepsCount);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction);
        }

        var loadRun = new LoadRunBuilder()
            .WithBehaviorProfiles(behaviorProfile)
            .WithLoadProfile(loadProfileBuilder.Build())
            .Build();

        // Act
        var result = await loadRun.RunAsync(Lifetime.Token);

        // Assert
        const double measurementError = 0.1;
        Assert.Single(result.Phases);
        Assert.Equal(targetOps, result.Phases[0].TargetOps);
        Assert.True(successRate - result.Phases[0].SuccessRate <= measurementError);
        Assert.True(errorRate - result.Phases[0].ErrorRate <= measurementError);
        Assert.True(timeoutRate - result.Phases[0].TimeoutRate <= measurementError);
        Assert.True(cancelRate - result.Phases[0].CancelRate <= measurementError);
    }
}