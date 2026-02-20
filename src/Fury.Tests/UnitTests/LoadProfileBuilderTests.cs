namespace Fury.Tests.UnitTests;

public sealed class LoadProfileBuilderTests
{
    [Fact]
    public void Build_EmptyPhases_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new LoadProfileBuilder().Build());

        // Assert
        Assert.Contains("loadPhases.Length ('0') must be a non-zero value", exception.Message);
    }

    [Fact]
    public void AddWarmupPhase_ZeroDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddWarmupPhase(TimeSpan.Zero, 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddWarmupPhase_NegativeDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddWarmupPhase(TimeSpan.Zero - TimeSpan.FromSeconds(1), 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddWarmupPhase_Defaults_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, targetOps)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(targetOps, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal(nameof(WarmupPhase), loadProfile.Phases[0].Name);
        Assert.False(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddWarmupPhase_Customs_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);
        var name = Guid.NewGuid().ToString();

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, targetOps, name, true)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(targetOps, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal(name, loadProfile.Phases[0].Name);
        Assert.True(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddWarmupPhase_TwoWarmUpPhases_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOpsFirst = 666;
        const int targetOpsSecond = 777;
        const string nameFirst = "First";
        const string nameSecond = "Second";
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, targetOpsFirst, nameFirst)
            .AddWarmupPhase(duration, targetOpsSecond, nameSecond, true)
            .Build();

        // Assert
        Assert.Equal(2, loadProfile.Phases.Count);

        var first = loadProfile.Phases[0];
        var second = loadProfile.Phases[1];

        Assert.Equal(targetOpsFirst, first.TargetOps);
        Assert.Equal(targetOpsFirst, first.InitialOps);
        Assert.Equal(duration, first.Duration);
        Assert.Equal(nameFirst, first.Name);
        Assert.False(first.CollectStatistics);

        Assert.Equal(targetOpsSecond, second.TargetOps);
        Assert.Equal(targetOpsFirst, second.InitialOps); // target ops предыдущей фазы
        Assert.Equal(duration, second.Duration);
        Assert.Equal(nameSecond, second.Name);
        Assert.True(second.CollectStatistics);
    }

    [Fact]
    public void AddRampUpPhase_ZeroDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddRampUpPhase(TimeSpan.Zero, 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddRampUpPhase_NegativeDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddRampUpPhase(TimeSpan.Zero - TimeSpan.FromSeconds(1), 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Theory]
    [InlineData(666, 1)]
    [InlineData(1000, 1)]
    [InlineData(1001, 1)]
    [InlineData(2000, 2)]
    public void AddRampUpPhase_Defaults_Should_ReturnExpectedResult(int ms, int stepsCount)
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(ms);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddRampUpPhase(duration, targetOps)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(0, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal("RampUpPhase", loadProfile.Phases[0].Name);
        Assert.Equal(stepsCount, ((RampPhase)loadProfile.Phases[0]).StepsCount);
        Assert.True(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddRampUpPhase_Customs_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);
        const int stepsCount = 666;
        var name = Guid.NewGuid().ToString();

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddRampUpPhase(duration, targetOps, stepsCount, name)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(0, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal(name, loadProfile.Phases[0].Name);
        Assert.Equal(stepsCount, ((RampPhase)loadProfile.Phases[0]).StepsCount);
        Assert.True(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddRampUpPhase_TwoRampUpPhases_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOpsFirst = 666;
        const int targetOpsSecond = 777;
        const string nameFirst = "First";
        const string nameSecond = "Second";
        const int stepsCountFirst = 666;
        const int stepsCountSecond = 777;
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddRampUpPhase(duration, targetOpsFirst, stepsCountFirst, nameFirst)
            .AddRampUpPhase(duration, targetOpsSecond, stepsCountSecond, nameSecond)
            .Build();

        // Assert
        Assert.Equal(2, loadProfile.Phases.Count);

        var first = (RampPhase)loadProfile.Phases[0];
        var second = (RampPhase)loadProfile.Phases[1];

        Assert.Equal(targetOpsFirst, first.TargetOps);
        Assert.Equal(0, first.InitialOps);
        Assert.Equal(duration, first.Duration);
        Assert.Equal(nameFirst, first.Name);
        Assert.Equal(stepsCountFirst, first.StepsCount);
        Assert.True(first.CollectStatistics);

        Assert.Equal(targetOpsSecond, second.TargetOps);
        Assert.Equal(targetOpsFirst, second.InitialOps); // target ops предыдущей фазы
        Assert.Equal(duration, second.Duration);
        Assert.Equal(nameSecond, second.Name);
        Assert.Equal(stepsCountSecond, second.StepsCount);
        Assert.True(second.CollectStatistics);
    }

    [Fact]
    public void AddRampDownPhase_ZeroDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddRampDownPhase(TimeSpan.Zero, 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddRampDownPhase_NegativeDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddRampDownPhase(TimeSpan.Zero - TimeSpan.FromSeconds(1), 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddRampDownPhase_SinglePhase_Should_ThrownException()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);

        var loadProfile = new LoadProfileBuilder();

        // Act
        var exception =
            Assert.Throws<InvalidOperationException>(() => loadProfile.AddRampDownPhase(duration, targetOps));

        // Assert
        Assert.Contains("No previous phases for initial ops.", exception.Message);
    }

    [Theory]
    [InlineData(666, 1)]
    [InlineData(1000, 1)]
    [InlineData(1001, 1)]
    [InlineData(2000, 2)]
    public void AddRampDownPhase_Defaults_Should_ReturnExpectedResult(int ms, int stepsCount)
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(ms);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, 1) // RampDown не может быть первой фазой
            .AddRampDownPhase(duration, targetOps)
            .Build();

        // Assert
        Assert.Equal(2, loadProfile.Phases.Count);

        var warmUp = loadProfile.Phases[0];
        var rampUp = (RampPhase)loadProfile.Phases[1];

        Assert.Equal(targetOps, rampUp.TargetOps);
        Assert.Equal(warmUp.TargetOps, rampUp.InitialOps);
        Assert.Equal(duration, rampUp.Duration);
        Assert.Equal("RampDownPhase", rampUp.Name);
        Assert.Equal(stepsCount, rampUp.StepsCount);
        Assert.True(rampUp.CollectStatistics);
    }

    [Fact]
    public void AddRampDownPhase_Customs_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);
        const int stepsCount = 666;
        var name = Guid.NewGuid().ToString();

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, targetOps) // RampDown не может быть первой фазой
            .AddRampDownPhase(duration, targetOps, stepsCount, name)
            .Build();

        // Assert
        Assert.Equal(2, loadProfile.Phases.Count);

        var warmUp = loadProfile.Phases[0];
        var rampUp = (RampPhase)loadProfile.Phases[1];

        Assert.Equal(targetOps, rampUp.TargetOps);
        Assert.Equal(warmUp.TargetOps, rampUp.InitialOps);
        Assert.Equal(duration, rampUp.Duration);
        Assert.Equal(name, rampUp.Name);
        Assert.Equal(stepsCount, rampUp.StepsCount);
        Assert.True(rampUp.CollectStatistics);
    }

    [Fact]
    public void AddFlatPhase_ZeroDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddFlatPhase(TimeSpan.Zero, 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddFlatPhase_NegativeDuration_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new LoadProfileBuilder().AddFlatPhase(TimeSpan.Zero - TimeSpan.FromSeconds(1), 1));

        // Assert
        Assert.Contains("Specified argument was out of the range of valid values. (Parameter 'Duration')",
            exception.Message);
    }

    [Fact]
    public void AddFlatPhase_Defaults_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddFlatPhase(duration, targetOps)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(targetOps, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal(nameof(FlatPhase), loadProfile.Phases[0].Name);
        Assert.True(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddFlatPhase_Customs_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);
        var name = Guid.NewGuid().ToString();

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddFlatPhase(duration, targetOps, name)
            .Build();

        // Assert
        Assert.Single(loadProfile.Phases);
        Assert.Equal(targetOps, loadProfile.Phases[0].TargetOps);
        Assert.Equal(targetOps, loadProfile.Phases[0].InitialOps);
        Assert.Equal(duration, loadProfile.Phases[0].Duration);
        Assert.Equal(name, loadProfile.Phases[0].Name);
        Assert.True(loadProfile.Phases[0].CollectStatistics);
    }

    [Fact]
    public void AddFlatPhase_TwoFlatPhases_Should_ReturnExpectedResult()
    {
        // Arrange
        const int targetOpsFirst = 666;
        const int targetOpsSecond = 777;
        const string nameFirst = "First";
        const string nameSecond = "Second";
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddFlatPhase(duration, targetOpsFirst, nameFirst)
            .AddFlatPhase(duration, targetOpsSecond, nameSecond)
            .Build();

        // Assert
        Assert.Equal(2, loadProfile.Phases.Count);

        var first = loadProfile.Phases[0];
        var second = loadProfile.Phases[1];

        Assert.Equal(targetOpsFirst, first.TargetOps);
        Assert.Equal(targetOpsFirst, first.InitialOps);
        Assert.Equal(duration, first.Duration);
        Assert.Equal(nameFirst, first.Name);
        Assert.True(first.CollectStatistics);

        Assert.Equal(targetOpsSecond, second.TargetOps);
        Assert.Equal(targetOpsSecond, second.InitialOps);
        Assert.Equal(duration, second.Duration);
        Assert.Equal(nameSecond, second.Name);
        Assert.True(second.CollectStatistics);
    }

    [Fact]
    public void AddMultiplePhases_Should_KeepCorrectOrder()
    {
        // Arrange
        const int targetOps = 666;
        var duration = TimeSpan.FromMilliseconds(666);

        // Act
        var loadProfile = new LoadProfileBuilder()
            .AddWarmupPhase(duration, targetOps)
            .AddRampUpPhase(duration, targetOps, name: "up")
            .AddFlatPhase(duration, targetOps)
            .AddRampDownPhase(duration, targetOps, name: "down")
            .Build();

        // Assert
        Assert.Equal(4, loadProfile.Phases.Count);

        var first = loadProfile.Phases[0];
        var second = loadProfile.Phases[1];
        var third = loadProfile.Phases[2];
        var forth = loadProfile.Phases[3];

        Assert.Equal(typeof(WarmupPhase), first.GetType());
        Assert.Equal(typeof(RampPhase), second.GetType());
        Assert.Equal(typeof(FlatPhase), third.GetType());
        Assert.Equal(typeof(RampPhase), forth.GetType());

        Assert.Equal("up", second.Name);
        Assert.Equal("down", forth.Name);
    }
}