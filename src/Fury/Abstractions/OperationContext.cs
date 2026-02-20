using System.Collections.Concurrent;

namespace Fury.Abstractions;

/// <summary>
/// Контекст выполнения операции.<br/>
/// Содержит метаданные для логики операций в контексте профилей поведения <see cref="IBehaviorProfile"/>.
/// </summary>
public sealed record OperationContext
{
    /// <summary>
    /// Словарь для хранения произвольных данных, связанных с операцией.<br/>
    /// Может использоваться для:<br/>
    /// - передачи параметров между операциями;<br/>
    /// - кэширования промежуточных результатов;<br/>
    /// - логирования контекста выполнения.
    /// </summary>
    public ConcurrentDictionary<string, object> Items { get; } = new();
}