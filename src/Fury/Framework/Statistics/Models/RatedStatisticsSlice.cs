using System.Diagnostics.CodeAnalysis;
using System.Text;
using Fury.Abstractions;

// ReSharper disable MemberCanBePrivate.Global

namespace Fury.Framework.Statistics.Models;

/// <summary>
/// Расширенный срез статистики с расчётными метриками производительности и качества выполнения операций
/// за весь тест и за текущую фазу. Наследует базовые счётчики от <see cref="StatisticsSlice"/>
/// и добавляет производные показатели.
/// </summary>
public record RatedStatisticsSlice : StatisticsSlice
{
    /// <summary>
    /// Текущая производительность с момента запуска нагрузочного теста.
    /// </summary>
    public double CurrentRunOps => StatisticsTools.CalculateRate(RunOperationsCount, RunDuration.TotalSeconds);

    /// <summary>
    /// Текущая производительность с момента запуска текущей фазы нагрузочного теста.
    /// </summary>
    public double CurrentPhaseOps => StatisticsTools.CalculateRate(PhaseOperationsCount, PhaseDuration.TotalSeconds);

    /// <summary>
    /// Доля успешно завершённых операций с момента запуска нагрузочного теста.<br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Success"/>.
    /// </summary>
    public double RunSuccessRate => StatisticsTools.CalculateRate(RunSuccessCount, RunOperationsCount);

    /// <summary>
    /// Доля успешно завершённых операций с момента запуска текущей фазы нагрузочного теста.<br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Success"/>.
    /// </summary>
    public double PhaseSuccessRate => StatisticsTools.CalculateRate(PhaseSuccessCount, PhaseOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска текущей фазы нагрузочного теста, завершившихся с ошибкой,
    /// не связанной с тайм-аутом или отменой.<br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Error"/>.
    /// </summary>
    public double RunErrorRate => StatisticsTools.CalculateRate(RunErrorCount, RunOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска текущей фазы нагрузочного теста, завершившихся с ошибкой,
    /// не связанной с тайм-аутом или отменой.<br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Error"/>.
    /// </summary>
    public double PhaseErrorRate => StatisticsTools.CalculateRate(PhaseErrorCount, PhaseOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска нагрузочного теста, превысивших допустимый тайм-аут выполнения.br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Timeout"/>.
    /// </summary>
    public double RunTimeoutRate => StatisticsTools.CalculateRate(RunTimeoutCount, RunOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска текущей фазы нагрузочного теста, превысивших допустимый тайм-аут выполнения.br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Timeout"/>.
    /// </summary>
    public double PhaseTimeoutRate => StatisticsTools.CalculateRate(PhaseTimeoutCount, PhaseOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска нагрузочного теста, прерванных по внешнему сигналу
    /// (например, через CancellationToken).br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Cancelled"/>.
    /// </summary>
    public double RunCancelRate => StatisticsTools.CalculateRate(RunCancelCount, RunOperationsCount);

    /// <summary>
    /// Доля операций с момента запуска текущей фазы нагрузочного теста, прерванных по внешнему сигналу
    /// (например, через CancellationToken).br/>
    /// Диапазон: 0.0 (0%) – 1.0 (100%). Соответствует статусу <see cref="OperationResultType.Cancelled"/>.
    /// </summary>
    public double PhaseCancelRate => StatisticsTools.CalculateRate(PhaseCancelCount, PhaseOperationsCount);

    /// <summary>
    /// Создаёт экземпляр <see cref="RatedStatisticsSlice"/> на основе базового среза статистики.
    /// </summary>
    /// <param name="slice">Исходный срез статистики (<see cref="StatisticsSlice"/>).</param>
    /// <exception cref="ArgumentNullException">Если <paramref name="slice"/> равен null.</exception>
    [SetsRequiredMembers]
    public RatedStatisticsSlice(StatisticsSlice slice) : base(slice)
    {
        ArgumentNullException.ThrowIfNull(slice);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.AppendLine($"RunSessionId: {RunSessionId}");
        sb.AppendLine($"PhaseTypeName: {PhaseTypeName}");
        sb.AppendLine($"PhaseName: {PhaseName}");

        sb.AppendLine($"RunDuration: {RunDuration}");
        sb.AppendLine($"PhaseDuration: {PhaseDuration}");

        sb.AppendLine($"RunOperationsCount: {RunOperationsCount}");
        sb.AppendLine($"PhaseOperationsCount: {PhaseOperationsCount}");

        sb.AppendLine($"CurrentRunOps: {CurrentRunOps:F2}");
        sb.AppendLine($"CurrentPhaseOps: {CurrentPhaseOps:F2}");

        sb.AppendLine($"RunSuccessRate: {RunSuccessRate:P2}");
        sb.AppendLine($"PhaseSuccessRate: {PhaseSuccessRate:P2}");

        sb.AppendLine($"RunErrorRate: {RunErrorRate:P2}");
        sb.AppendLine($"PhaseErrorRate: {PhaseErrorRate:P2}");

        sb.AppendLine($"RunTimeoutRate: {RunTimeoutRate:P2}");
        sb.AppendLine($"PhaseTimeoutRate: {PhaseTimeoutRate:P2}");

        sb.AppendLine($"RunCancelRate: {RunCancelRate:P2}");
        sb.Append($"PhaseCancelRate: {PhaseCancelRate:P2}");

        return sb.ToString();
    }
}