namespace Fury.Abstractions;

/// <summary>
/// Профиль поведения — набор операций, выполняемых в рамках нагрузочного теста.<br/>
/// Определяет, какие операции и в каком контексте будут исполняться.
/// </summary>
public interface IBehaviorProfile
{
    /// <summary>
    /// Коллекция операций, которые должны быть выполнены в рамках профиля.<br/>
    /// Порядок и состав операций определяют логику нагрузочного сценария.
    /// </summary>
    IReadOnlyCollection<IOperation> Operations { get; }
}