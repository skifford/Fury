using Fury.Abstractions;
using Fury.Framework.Statistics.Models;
using Fury.Framework.Statistics.Realtime;
using Fury.Tests.Infrastructure;
using Fury.Tests.Infrastructure.Operations;
using Microsoft.Extensions.Logging;

namespace Fury.Tests.UnitTests;

public sealed class LoadRunBuilderTests
{
    private sealed record EmptyBehaviorProfile : IBehaviorProfile
    {
        public IReadOnlyCollection<IOperation> Operations { get; } = [];
    }

    private sealed record MockRealtimeStatisticsHandler : IRealtimeStatisticsHandler
    {
        public Task HandleAsync(StatisticsSlice slice, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private readonly LoadProfile _loadProfile = new LoadProfileBuilder()
        .AddFlatPhase(TimeSpan.FromMilliseconds(100), 100)
        .Build();

    private readonly IBehaviorProfile _behaviorProfile = new TestBehaviorProfile().AddOperation<TestSuccessOperation>();

    [Fact]
    public void LoadRunBuilder_WithoutLoadProfile_Should_ThrownException()
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentException>(() => new LoadRunBuilder().Build());

        // Assert
        Assert.Contains("Load profile is not registered.", exception.Message);
    }

    [Fact]
    public void LoadRunBuilder_WithoutBehaviorProfiles_Should_ThrownException()
    {
        // Arrange
        var loadRunBuilder = new LoadRunBuilder()
            .WithLoadProfile(_loadProfile);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => loadRunBuilder.Build());

        // Assert
        Assert.Contains("Behavior profiles are not registered or have no operations.", exception.Message);
    }

    [Fact]
    public void LoadRunBuilder_WithEmptyBehaviorProfile_Should_ThrownException()
    {
        // Arrange
        var loadRunBuilder = new LoadRunBuilder()
            .WithLoadProfile(_loadProfile)
            .WithBehaviorProfiles(new EmptyBehaviorProfile());

        // Act
        var exception = Assert.Throws<ArgumentException>(() => loadRunBuilder.Build());

        // Assert
        Assert.Contains("Behavior profiles are not registered or have no operations.", exception.Message);
    }

    [Fact]
    public void LoadRunBuilder_Defaults_Should_ReturnExpectedResult()
    {
        // Arrange
        var defaultConfiguration = LoadRunConfiguration.Default();

        // Act
        var result = new LoadRunBuilder()
            .WithLoadProfile(_loadProfile)
            .WithBehaviorProfiles(_behaviorProfile)
            .Build();

        // Assert
        Assert.NotEqual(result.RunSessionId, Guid.Empty);
        Assert.Equal(result.StartTime, DateTimeOffset.MinValue);
        Assert.Null(result.EndTime);
        Assert.NotEqual(result.Duration, TimeSpan.Zero);
        Assert.Equal(result.Configuration.LoadProfile, _loadProfile);
        Assert.Equal(result.Configuration.Name, defaultConfiguration.Name);
        Assert.Equal(result.Configuration.WorkersCount, defaultConfiguration.WorkersCount);
        Assert.Equal(result.Configuration.LogLevel, defaultConfiguration.LogLevel);

        Assert.Null(result.Configuration.RealtimeStatisticsConfiguration);

        Assert.Equal(
            result.Configuration.RealtimeStatisticsConfiguration,
            defaultConfiguration.RealtimeStatisticsConfiguration);
    }

    [Fact]
    public void LoadRunBuilder_Customs_Should_ReturnExpectedResult()
    {
        // Arrange
        const string name = "Custom";
        const int workersCount = 4;
        const LogLevel logLevel = LogLevel.Trace;

        var refreshPeriod = TimeSpan.FromSeconds(1);

        // Act
        var result = new LoadRunBuilder()
            .WithLoadProfile(_loadProfile)
            .WithBehaviorProfiles(_behaviorProfile)
            .WithName(name)
            .WithWorkersCount(workersCount)
            .WithLogLevel(logLevel)
            .WithRealtimeStatistics(builder => builder
                .WithRefreshPeriod(refreshPeriod)
                .WithHandler<MockRealtimeStatisticsHandler>())
            .Build();

        // Assert
        Assert.NotEqual(result.RunSessionId, Guid.Empty);
        Assert.Equal(result.StartTime, DateTimeOffset.MinValue);
        Assert.Null(result.EndTime);
        Assert.NotEqual(TimeSpan.Zero, result.Duration);
        Assert.Equal(_loadProfile, result.Configuration.LoadProfile);
        Assert.Equal(name, result.Configuration.Name);
        Assert.Equal(workersCount, result.Configuration.WorkersCount);
        Assert.Equal(logLevel, result.Configuration.LogLevel);

        Assert.NotNull(result.Configuration.RealtimeStatisticsConfiguration);
        Assert.True(result.Configuration.RealtimeStatisticsConfiguration.Settings.Enabled);
        Assert.Equal(refreshPeriod, result.Configuration.RealtimeStatisticsConfiguration.Settings.RefreshPeriod);
        Assert.Single(result.Configuration.RealtimeStatisticsConfiguration.Handlers);

        Assert.Equal(
            typeof(MockRealtimeStatisticsHandler),
            result.Configuration.RealtimeStatisticsConfiguration.Handlers.Single());
    }
}