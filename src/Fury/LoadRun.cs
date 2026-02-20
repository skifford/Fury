using Fury.Framework.Generation;
using Fury.Framework.Logging;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

// ReSharper disable MemberCanBePrivate.Global

namespace Fury;

/// <summary>
/// Основной класс для запуска и управления нагрузочным тестом.<br/>
/// Оркестрирует регистрацию профилей нагрузки, поведение операций, сбор статистики
/// и выполнение теста через генератор нагрузки.
/// </summary>
public sealed class LoadRun
{
    private readonly ServiceCollection _services = [];

    /// <summary>
    /// Уникальный идентификатор сессии запуска теста.<br/>
    /// Генерируется автоматически при создании экземпляра <see cref="LoadRun"/>.<br/>
    /// Используется для корреляции логов и статистики.
    /// </summary>
    public Guid RunSessionId { get; } = Guid.NewGuid();

    /// <summary>
    /// Время начала выполнения теста (устанавливается при вызове <see cref="RunAsync"/>).
    /// </summary>
    public DateTimeOffset StartTime { get; private set; }

    /// <summary>
    /// Время окончания выполнения теста (устанавливается после завершения <see cref="RunAsync"/>).<br/>
    /// Может быть null, если тест ещё не завершён.
    /// </summary>
    public DateTimeOffset? EndTime { get; private set; }

    /// <summary>
    /// Общая длительность выполнения теста.<br/>
    /// Рассчитывается как разница между <see cref="EndTime"/> и <see cref="StartTime"/>.<br/>
    /// Если тест не завершён, используется текущее время (<see cref="DateTimeOffset.UtcNow"/>).
    /// </summary>
    public TimeSpan Duration => (EndTime ?? DateTimeOffset.UtcNow) - StartTime;

    internal LoadRunConfiguration Configuration { get; }

    internal LoadRun(LoadRunConfiguration configuration)
    {
        Configuration = configuration;
        foreach (var handler in configuration.RealtimeStatisticsConfiguration?.Handlers ?? [])
        {
            _services.TryAddEnumerable(ServiceDescriptor.Scoped(typeof(IRealtimeStatisticsHandler), handler));
        }
    }

    /// <summary>
    /// Асинхронно запускает выполнение нагрузочного теста с заданными настройками.<br/>
    /// Инициализирует DI‑контейнер, генератор нагрузки и собирает результаты.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат выполнения теста (<see cref="LoadRunResult"/>).</returns>
    /// <exception cref="ArgumentNullException">Если профиль нагрузки не зарегистрирован.</exception>
    public async Task<LoadRunResult> RunAsync(CancellationToken cancellationToken)
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        await using var provider = _services
            .AddSingleton(cts)
            .AddLogging(builder => builder.AddConsole().SetMinimumLevel(Configuration.LogLevel))
            .AddLoadGenerationServices(Configuration.BehaviorProfilesRegistrar)
            .BuildServiceProvider();

        var logger = provider.GetRequiredService<ILogger<LoadRun>>();

        await using var generator = provider.GetRequiredService<ILoadGenerator>();

        var settings = new LoadGeneratorRunSettings
        {
            RunSessionId = RunSessionId,
            WorkerCount = Configuration.WorkersCount,
            LoadProfile = Configuration.LoadProfile,
            RealtimeStatistics = Configuration.RealtimeStatisticsConfiguration?.Settings ?? new()
        };

        logger.WelcomeToFury();
        logger.LoadRunStarting(Configuration.Name);

        StartTime = DateTimeOffset.UtcNow;
        var result = await generator.RunAsync(settings, cts.Token).ConfigureAwait(false);
        EndTime = DateTimeOffset.UtcNow;

        await cts.CancelAsync().ConfigureAwait(false);
        logger.LoadRunCompleted(Configuration.Name, Duration);

        return result with { TotalDuration = Duration };
    }
}