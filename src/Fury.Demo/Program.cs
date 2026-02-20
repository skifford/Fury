using Fury;
using Fury.Demo;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var provider = new ServiceCollection()
    .AddSingleton<CancellationTokenSource>()
    .AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information))
    .BuildServiceProvider();

var cts = provider.GetRequiredService<CancellationTokenSource>();
var logger = provider.GetRequiredService<ILogger<Program>>();

var loadProfile = new LoadProfileBuilder()
    .AddWarmupPhase(duration: TimeSpan.FromSeconds(2), targetOps: 10, name: "Греем двигатель", collectStatistics: true)
    .AddRampUpPhase(duration: TimeSpan.FromSeconds(10), targetOps: 100, name: "Разгон")
    .AddFlatPhase(duration: TimeSpan.FromSeconds(10), targetOps: 100, name: "Дорога дальняя")
    .AddRampDownPhase(duration: TimeSpan.FromSeconds(10), targetOps: 10, name: "Торможение")
    .Build();

var loadRun = new LoadRunBuilder()
    .WithBehaviorProfiles(new DelayBehaviorProfile())
    .WithLoadProfile(loadProfile)
    .WithName("Demo")
    .WithWorkersCount(4)
    .WithRealtimeStatistics(builder => builder
        .WithRefreshPeriod(TimeSpan.FromSeconds(2))
        .WithHandler<LoggerRealtimeStatisticsHandler>())
    .WithLogLevel(LogLevel.Information)
    .Build();

var result = await loadRun.RunAsync(cts.Token).ConfigureAwait(false);

logger.LogInformation($"Demo load results:{Environment.NewLine}{result}");