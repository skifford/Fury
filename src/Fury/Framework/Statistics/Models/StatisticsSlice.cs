using Fury.Abstractions;

namespace Fury.Framework.Statistics.Models;

/// <summary>
/// Срез статистики.
/// </summary>
public record StatisticsSlice
{
    /// <summary>
    /// Уникальный идентификатор сессии нагрузочного теста, к которой относятся данные.
    /// Позволяет связывать срез статистики с конкретным запуском теста.
    /// </summary>
    public Guid RunSessionId { get; init; }

    /// <summary>
    /// Название типа текущей фазы нагрузочного теста (WarmUp, RampUp и т.д.).
    /// </summary>
    public required string PhaseTypeName { get; init; }

    /// <summary>
    /// Пользовательское название текущей фазы нагрузочного теста.
    /// </summary>
    public required string PhaseName { get; init; }

    /// <summary>
    /// Интервал времени, прошедший с момента запуска нагрузочного теста.
    /// </summary>
    public TimeSpan RunDuration { get; init; }

    /// <summary>
    /// Интервал времени, прошедший с момента запуска текущей фазы нагрузочного теста.
    /// </summary>
    public TimeSpan PhaseDuration { get; init; }

    /// <summary>
    /// Общее количество операций, выполненных с момента запуска нагрузочного теста.
    /// Включает все исходы: успех, ошибки, тайм-ауты, отмены.
    /// </summary>
    public long RunOperationsCount { get; init; }

    /// <summary>
    /// Общее количество операций, выполненных с момента запуска текущей фазы нагрузочного теста.
    /// Включает все исходы: успех, ошибки, тайм-ауты, отмены.
    /// </summary>
    public long PhaseOperationsCount { get; init; }

    /// <summary>
    /// Количество успешно завершённых операций с момента запуска нагрузочного теста.
    /// Операция считается успешной, если вернула статус <see cref="OperationResultType.Success"/>.
    /// </summary>
    public long RunSuccessCount { get; init; }

    /// <summary>
    /// Количество успешно завершённых операций с момента запуска текущей фазы нагрузочного теста.
    /// Операция считается успешной, если вернула статус <see cref="OperationResultType.Success"/>.
    /// </summary>
    public long PhaseSuccessCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска нагрузочного теста, завершившихся с ошибкой,
    /// не связанной с тайм-аутом или отменой. Соответствует статусу <see cref="OperationResultType.Error"/>.
    /// </summary>
    public long RunErrorCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска текущей фазы нагрузочного теста, завершившихся с ошибкой,
    /// не связанной с тайм-аутом или отменой. Соответствует статусу <see cref="OperationResultType.Error"/>.
    /// </summary>
    public long PhaseErrorCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска нагрузочного теста, превысивших допустимый тайм-аут выполнения.
    /// Соответствует статусу <see cref="OperationResultType.Timeout"/>.
    /// </summary>
    public long RunTimeoutCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска текущей фазы нагрузочного теста,
    /// превысивших допустимый тайм-аут выполнения. Соответствует статусу <see cref="OperationResultType.Timeout"/>.
    /// </summary>
    public long PhaseTimeoutCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска нагрузочного теста, прерванных по внешнему сигналу
    /// (например, через CancellationToken). Соответствует статусу <see cref="OperationResultType.Cancelled"/>.
    /// </summary>
    public long RunCancelCount { get; init; }

    /// <summary>
    /// Количество операций с момента запуска текущей фазы нагрузочного теста, прерванных по внешнему сигналу
    /// (например, через CancellationToken). Соответствует статусу <see cref="OperationResultType.Cancelled"/>.
    /// </summary>
    public long PhaseCancelCount { get; init; }
}