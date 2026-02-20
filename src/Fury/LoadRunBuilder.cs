using Fury.Abstractions;
using Fury.Framework.Statistics.Realtime;
using Microsoft.Extensions.Logging;

namespace Fury;

/// <summary>
/// Строитель для конфигурации и создания экземпляра <see cref="LoadRun"/>.<br/>
/// Позволяет пошагово задать параметры нагрузочного теста: профиль нагрузки, профили поведения,
/// количество воркеров, уровень логирование и сбор статистики в реальном времени.
/// </summary>
public sealed class LoadRunBuilder
{
    private readonly LoadRunConfiguration _configuration = LoadRunConfiguration.Default();

    /// <summary>
    /// Создаёт и возвращает сконфигурированный экземпляр <see cref="LoadRun"/>.
    /// </summary>
    /// <returns>Готовый к запуску объект <see cref="LoadRun"/>.</returns>
    public LoadRun Build()
    {
        _configuration.Validate();
        return new LoadRun(_configuration);
    }

    /// <summary>
    /// Добавляет профили поведения операций, которые будут использоваться в тесте.
    /// </summary>
    /// <param name="profiles">Массив профилей поведения (<see cref="IBehaviorProfile"/>).</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    public LoadRunBuilder WithBehaviorProfiles(params IBehaviorProfile[] profiles)
    {
        _configuration.BehaviorProfilesRegistrar.Register(profiles);
        return this;
    }

    /// <summary>
    /// Задаёт профиль нагрузки для теста, определяющий фазы и параметры выполнения.
    /// </summary>
    /// <param name="profile">Профиль нагрузки (<see cref="LoadProfile"/>).</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    public LoadRunBuilder WithLoadProfile(LoadProfile profile)
    {
        _configuration.LoadProfile = profile;
        return this;
    }

    /// <summary>
    /// Устанавливает имя запуска теста для идентификации в логах и отчётах.
    /// </summary>
    /// <param name="name">Название теста.</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    /// <exception cref="ArgumentException">Если <paramref name="name"/> null или пустому значению.</exception>
    public LoadRunBuilder WithName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _configuration.Name = name;
        return this;
    }

    /// <summary>
    /// Задаёт количество воркеров (потоков) для выполнения операций.
    /// Ограничивается количеством процессорных ядер системы.
    /// </summary>
    /// <param name="workersCount">Желаемое количество воркеров.</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Если <paramref name="workersCount"/> равен 0.</exception>
    public LoadRunBuilder WithWorkersCount(int workersCount)
    {
        ArgumentOutOfRangeException.ThrowIfZero(workersCount);
        _configuration.WorkersCount = Math.Min(workersCount, Environment.ProcessorCount);
        return this;
    }

    /// <summary>
    /// Конфигурирует механизм сбора и обработки статистики в режиме реального времени.
    /// </summary>
    /// <param name="configure">Делегат, определяющий настройки через
    /// <see cref="RealtimeStatisticsConfigurationBuilder"/>.</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    /// <exception cref="ArgumentNullException">Если <paramref name="configure"/> null.</exception>
    /// <remarks>
    /// Для функционирования механизма необходимо зарегистрировать хотя бы один обработчик статистики,
    /// реализующий интерфейс <see cref="IRealtimeStatisticsHandler"/>, через <see cref="RealtimeStatisticsConfigurationBuilder"/>.
    /// Без этого сбор статистики в реальном времени не будет иметь эффекта.
    /// </remarks>
    public LoadRunBuilder WithRealtimeStatistics(Action<RealtimeStatisticsConfigurationBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var builder = new RealtimeStatisticsConfigurationBuilder();
        configure.Invoke(builder);
        _configuration.RealtimeStatisticsConfiguration = builder.Build();
        return this;
    }

    /// <summary>
    /// Устанавливает уровень логирования для теста.
    /// </summary>
    /// <param name="level">Уровень логирования (<see cref="LogLevel"/>).
    /// По умолчанию - <see cref="LogLevel.Information" />
    /// </param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public LoadRunBuilder WithLogLevel(LogLevel level)
    {
        _configuration.LogLevel = level;
        return this;
    }
}