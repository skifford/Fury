// ReSharper disable UnusedAutoPropertyAccessor.Global

namespace Fury.Abstractions;

/// <summary>
/// Результат выполнения отдельной операции в рамках нагрузочного теста.
/// </summary>
public readonly record struct OperationResult
{
    /// <summary>
    /// Тип результата операции, определяющий её статус завершения.<br/>
    /// После завершения операции всегда устанавливайте корректный статус (Success, Failure и т.д. - НЕ Unknown),
    /// иначе статистика будет неверной.
    /// </summary>
    public required OperationResultType ResultType { get; init; }

    /// <summary>
    /// Дополнительное текстовое описание ошибки (если операция завершилась с ошибкой).
    /// </summary>
    public string? ErrorMessage { get; init; }
}