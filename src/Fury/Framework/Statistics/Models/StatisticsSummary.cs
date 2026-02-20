using System.Diagnostics.CodeAnalysis;

namespace Fury.Framework.Statistics.Models;

/// <summary>
/// Расширенная сводка статистики нагрузочного теста.
/// </summary>
public sealed record StatisticsSummary : RatedStatisticsSlice
{
    /// <summary>
    /// Сводка по показателям задержки (latency) операций.<br/>
    /// Содержит перцентили (P50, P95, P99, P999) и среднее значение.
    /// </summary>
    public LatencySummary Latencies { get; }

    /// <summary>
    /// Создаёт экземпляр сводки статистики на основе среза данных и показателей задержки.<br/>
    /// </summary>
    /// <param name="slice">Базовый срез статистики (<see cref="StatisticsSlice"/>),
    /// содержащий метрики выполнения.</param>
    /// <param name="latencySummary">Сводка по задержкам (<see cref="LatencySummary"/>).</param>
    /// <exception cref="ArgumentNullException">
    /// Выбрасывается, если <paramref name="slice"/> или <paramref name="latencySummary"/> равен null.
    /// </exception>
    [SetsRequiredMembers]
    public StatisticsSummary(StatisticsSlice slice, LatencySummary latencySummary) : base(slice)
    {
        Latencies = latencySummary;
    }
}