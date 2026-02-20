namespace Fury.Framework.Statistics.Realtime;

/// <summary>
/// Строитель для конфигурации механизма сбора статистики в реальном времени.<br/>
/// Позволяет задать период обновления и зарегистрировать обработчики (<see cref="IRealtimeStatisticsHandler"/>).
/// </summary>
public sealed class RealtimeStatisticsConfigurationBuilder
{
    private readonly List<Type> _handlers = [];
    private TimeSpan _period = TimeSpan.FromSeconds(RealtimeStatisticsSettings.DefaultRefreshPeriodSeconds);

    internal RealtimeStatisticsConfiguration Build()
    {
        return new RealtimeStatisticsConfiguration
        {
            Settings = new RealtimeStatisticsSettings
            {
                Enabled = true,
                RefreshPeriod = _period
            },
            Handlers = _handlers
        };
    }

    /// <summary>
    /// Задаёт период времени между обновлениями статистики.
    /// </summary>
    /// <param name="refreshPeriod">Интервал обновления.</param>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Если <paramref name="refreshPeriod"/> отрицательный или равен нулю.
    /// </exception>
    public RealtimeStatisticsConfigurationBuilder WithRefreshPeriod(TimeSpan refreshPeriod)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(refreshPeriod.Ticks);
        _period = refreshPeriod;
        return this;
    }

    /// <summary>
    /// Регистрирует обработчик статистики.
    /// </summary>
    /// <typeparam name="T">Тип обработчика, должен реализовывать <see cref="IRealtimeStatisticsHandler"/>.</typeparam>
    /// <returns>Текущий экземпляр строителя для продолжения цепочки вызовов.</returns>
    public RealtimeStatisticsConfigurationBuilder WithHandler<T>() where T : IRealtimeStatisticsHandler
    {
        _handlers.Add(typeof(T));
        return this;
    }
}