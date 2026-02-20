namespace Fury.Abstractions;

/// <summary>
/// Представляет отдельную операцию в рамках нагрузочного тестирования.
/// </summary>
/// <remarks>
/// Операция — логическая единица работы:<br/>
/// - запрос (HTTP, gRPC, AMQP и т.д.);<br/>
/// - группа запросов в одном контексте - условная сессия;<br/>
/// - бизнес-операция (открытие страницы или карточки, авторизация, формирование отчёта и т.д).
/// </remarks>
public interface IOperation
{
    /// <summary>
    /// Человекочитаемое имя операции. Используется в отчётах, логах и метриках для идентификации.<br/>
    /// Пример: "LoginRequest", "CreateOrder".
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Максимальный допустимый тайм-аут выполнения операции.
    /// Если операция не завершается в указанный срок, она считается просроченной.
    /// </summary>
    TimeSpan Timeout { get; }

    /// <summary>
    /// Контекст выполнения операции.
    /// </summary>
    OperationContext Context { get; }

    /// <summary>
    /// Асинхронно выполняет операцию.
    /// </summary>
    /// <param name="cancellationToken">
    /// Токен отмены, позволяющий прервать выполнение операции извне.
    /// </param>
    /// <returns>
    /// Задача, результатом которой является <see cref="OperationResult"/> -
    /// статус и метаданные завершения операции.
    /// </returns>
    ValueTask<OperationResult> RunAsync(CancellationToken cancellationToken);
}