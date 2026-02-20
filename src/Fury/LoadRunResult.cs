using System.Text;

namespace Fury;

/// <summary>
/// Результат выполнения нагрузочного теста (сессии).<br/>
/// Содержит метаданные сессии и детализированные результаты по каждой фазе нагрузки.
/// </summary>
public record LoadRunResult
{
    /// <summary>
    /// Уникальный идентификатор сессии нагрузочного теста.
    /// </summary>
    public required Guid RunSessionId { get; init; }

    /// <summary>
    /// Количество рабочих потоков (воркеров), задействованных в тесте.<br/>
    /// Определяет загрузку CPU для распараллеливания выполнения операций.
    /// </summary>
    public required int WorkersCount { get; init; }

    /// <summary>
    /// Общая продолжительность сессии нагрузочного теста (от старта до завершения всех фаз).<br/>
    /// Включает время выполнения всех фаз и возможные паузы между ними.
    /// </summary>
    public required TimeSpan TotalDuration { get; init; }

    /// <summary>
    /// Результаты выполнения каждой фазы нагрузки в рамках сессии.<br/>
    /// Порядок элементов соответствует порядку добавления фаз в профиль нагрузки.
    /// </summary>
    public required IReadOnlyList<LoadPhaseResult> Phases { get; init; }

    /// <inheritdoc />
    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.AppendLine($"RunSessionId: {RunSessionId}");
        sb.AppendLine($"WorkersCount: {WorkersCount}");
        sb.AppendLine($"TotalDuration: {TotalDuration}");
        sb.AppendLine();
        sb.AppendLine("Phases:");
        sb.AppendLine("-------");

        if (Phases.Count > 0)
        {
            foreach (var phase in Phases)
            {
                sb.AppendLine(phase.ToString());
                sb.AppendLine();
            }
        }
        else
        {
            sb.Append("No phases with collected statistics.");
        }

        return sb.ToString();
    }
}