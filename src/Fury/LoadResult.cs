using Fury.Framework.Statistics;

// ReSharper disable MemberCanBeProtected.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Fury;

/// <summary>
/// Базовый тип для результатов нагрузочного тестирования.
/// </summary>
public record LoadResult
{
    /// <summary>
    /// Уникальный идентификатор сессии нагрузочного теста.
    /// </summary>
    public required Guid RunSessionId { get; init; }

    /// <summary>
    /// Продолжительность фазы нагрузочного теста.
    /// </summary>
    public TimeSpan PhaseDuration { get; init; }

    /// <summary>
    /// Общее количество выполненных операций за фазу. Включает успешные, ошибочные, прерванные и просроченные операции.
    /// </summary>
    public long OperationsCount { get; init; }

    /// <summary>
    /// Количество успешно завершённых операций. Операции без ошибок, тайм‑аутов и прерываний.
    /// </summary>
    public long SuccessCount { get; init; }

    /// <summary>
    /// Количество операций, завершившихся с ошибкой. Не включает тайм‑ауты и прерывания (отслеживаются отдельно).
    /// </summary>
    public long ErrorCount { get; init; }

    /// <summary>
    /// Количество операций, превысивших установленный тайм‑аут. Считаются отдельно от общих ошибок.
    /// </summary>
    public long TimeoutCount { get; init; }

    /// <summary>
    /// Количество прерванных операций (например, по сигналу остановки теста).
    /// Не считаются ошибками или тайм‑аутами.
    /// </summary>
    public long CancelCount { get; init; }

    /// <summary>
    /// Средняя производительность генерации нагрузки (операций в секунду) в течение фазы.
    /// Рассчитывается как отношение <see cref="OperationsCount"/> к количеству секунд в <see cref="PhaseDuration"/>.
    /// </summary>
    public double AverageOps => StatisticsTools.CalculateRate(OperationsCount, PhaseDuration.TotalSeconds);

    /// <summary>
    /// Доля успешных операций от общего числа (<see cref="SuccessCount"/> / <see cref="OperationsCount"/>).
    /// Возвращает значение от 0.0 до 1.0.
    /// </summary>
    public double SuccessRate => StatisticsTools.CalculateRate(SuccessCount, OperationsCount);

    /// <summary>
    /// Доля успешных операций от общего числа (<see cref="ErrorCount"/> / <see cref="OperationsCount"/>).
    /// Возвращает значение от 0.0 до 1.0.
    /// </summary>
    public double ErrorRate => StatisticsTools.CalculateRate(ErrorCount, OperationsCount);

    /// <summary>
    /// Доля успешных операций от общего числа (<see cref="TimeoutCount"/> / <see cref="OperationsCount"/>).
    /// Возвращает значение от 0.0 до 1.0.
    /// </summary>
    public double TimeoutRate => StatisticsTools.CalculateRate(TimeoutCount, OperationsCount);

    /// <summary>
    /// Доля успешных операций от общего числа (<see cref="CancelCount"/> / <see cref="OperationsCount"/>).
    /// Возвращает значение от 0.0 до 1.0.
    /// </summary>
    public double CancelRate => StatisticsTools.CalculateRate(CancelCount, OperationsCount);

    /// <summary>
    /// Единица измерения задержки (в секундах).<br/>
    /// Например: 1 → секунды, 1 000 - миллисекунды (в 1 секунде 1 000 миллисекунд), 1 000 000 → микросекунды.<br/>
    /// Используется для интерпретации значений задержек.
    /// </summary>
    public int LatencyUnitsInSecond { get; init; }

    /// <summary>
    /// Среднее время выполнения операции (в единицах <see cref="LatencyUnitsInSecond"/>).
    ///</summary>
    public double LatencyMean { get; init; }

    /// <summary>
    /// 50‑й перцентиль задержек (медиана).
    /// 50% операций выполняются быстрее этого значения.
    /// </summary>
    public double LatencyP50 { get; init; }

    /// <summary>
    /// 95‑й перцентиль задержек.
    /// 95% операций выполняются быстрее этого значения.
    /// </summary>
    public double LatencyP95 { get; init; }

    /// <summary>
    /// 99‑й перцентиль задержек.
    /// 99% операций выполняются быстрее этого значения.
    /// </summary>
    public double LatencyP99 { get; init; }

    /// <summary>
    /// 99.9‑й перцентиль задержек.
    /// 99.9% операций выполняются быстрее этого значения.
    /// </summary>
    public double LatencyP999 { get; init; }
}