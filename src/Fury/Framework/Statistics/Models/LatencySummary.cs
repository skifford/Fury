namespace Fury.Framework.Statistics.Models;

/// <summary>
/// Краткая сводка по показателям задержки (latency) операций.<br/>
/// Содержит статистические метрики: среднее значение и перцентили.
/// </summary>
public record LatencySummary
{
    /// <summary>
    /// Количество единиц измерения задержки в одной секунде.<br/>
    /// По умолчанию — 1 000 000 (микросекунды).<br/>
    /// Используется для интерпретации значений метрик (например, Mean, P50 и т. д.).
    /// </summary>
    public int LatencyUnitsInSecond { get; init; } = 1_000_000;

    /// <summary>
    /// Среднее значение задержки (математическое ожидание).<br/>
    /// Выражено в единицах, заданных через <see cref="LatencyUnitsInSecond"/>.
    /// </summary>
    public double Mean { get; init; }

    /// <summary>
    /// 50‑й перцентиль (медиана) задержки.<br/>
    /// 50 % операций выполняются быстрее или за это время.<br/>
    /// Единицы измерения соответствуют <see cref="LatencyUnitsInSecond"/>.
    /// </summary>
    public double P50 { get; init; }

    /// <summary>
    /// 95‑й перцентиль задержки.<br/>
    /// 95 % операций выполняются быстрее или за это время.<br/>
    /// Критический порог для большинства SLA.<br/>
    /// Единицы измерения соответствуют <see cref="LatencyUnitsInSecond"/>.
    /// </summary>
    public double P95 { get; init; }

    /// <summary>
    /// 99‑й перцентиль задержки.<br/>
    /// 99 % операций выполняются быстрее или за это время.<br/>
    /// Показатель для выявления редких, но значимых задержек.<br/>
    /// Единицы измерения соответствуют <see cref="LatencyUnitsInSecond"/>.
    /// </summary>
    public double P99 { get; init; }

    /// <summary>
    /// 99.9‑й перцентиль задержки.<br/>
    /// 99.9 % операций выполняются быстрее или за это время.<br/>
    /// Используется для анализа «хвостов» распределения (extreme cases).<br/>
    /// Единицы измерения соответствуют <see cref="LatencyUnitsInSecond"/>.
    /// </summary>
    public double P999 { get; init; }
}