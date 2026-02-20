using System.Text;
using Fury.Framework.Statistics;

// ReSharper disable MemberCanBePrivate.Global

namespace Fury;

/// <summary>
/// Результат выполнения отдельной фазы нагрузочного тестирования.<br/>
/// Содержит метрики производительности и отклонения от целевой нагрузки.
/// </summary>
public record LoadPhaseResult : LoadResult
{
    /// <summary>
    /// Название типа фазы - WarmUp, RampUp и т.д.
    /// </summary>
    public required string PhaseTypeName { get; init; }

    /// <summary>
    /// Пользовательское название фазы, заданное в профиле нагрузки.<br/>
    /// Используется для идентификации в отчётах и логах.
    /// </summary>
    public required string PhaseName { get; init; }

    /// <summary>
    /// Целевая нагрузка фазы в операциях в секунду, заданная при конфигурации профиля нагрузки.
    /// </summary>
    public int TargetOps { get; init; }

    /// <summary>
    /// Относительная ошибка выполнения нагрузки (в долях единицы).
    /// Рассчитывается как: 1 - <see cref="LoadResult.AverageOps"/> / <see cref="TargetOps"/>).<br/>
    /// Значения:<br/>
    /// - 0.0 → нагрузка выполнена точно;<br/>
    /// - &gt; 0.0 → недобор операций (можно наблюдать при росте нагрузки);<br/>
    /// - &lt; 0.0 → перевыполнение(можно наблюдать при снижении нагрузки).<br/>
    /// </summary>
    public double OpsError => 1 - StatisticsTools.CalculateRate(AverageOps, TargetOps);

    /// <inheritdoc />
    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.AppendLine($"PhaseTypeName: {PhaseTypeName}");
        sb.AppendLine($"PhaseName: {PhaseName}");
        sb.AppendLine($"PhaseDuration: {PhaseDuration}");

        sb.AppendLine($"TargetOps: {TargetOps:F0}");
        sb.AppendLine($"AverageOps: {AverageOps:F2}");
        sb.AppendLine($"OpsError: {OpsError:P2}");

        sb.AppendLine($"OperationsCount: {OperationsCount}");
        sb.AppendLine($"SuccessCount: {SuccessCount}");
        sb.AppendLine($"ErrorsCount: {ErrorCount}");
        sb.AppendLine($"TimeoutsCount: {TimeoutCount}");
        sb.AppendLine($"CancelsCount: {CancelCount}");

        sb.AppendLine($"SuccessRate: {SuccessRate:P2}");
        sb.AppendLine($"ErrorRate: {ErrorRate:P2}");
        sb.AppendLine($"TimeoutRate: {TimeoutRate:P2}");
        sb.AppendLine($"CancelRate: {CancelRate:P2}");

        sb.AppendLine($"LatencyMean: {ToMilliseconds(LatencyMean, LatencyUnitsInSecond):F0} ms");
        sb.AppendLine($"LatencyP50: {ToMilliseconds(LatencyP50, LatencyUnitsInSecond):F0} ms");
        sb.AppendLine($"LatencyP95: {ToMilliseconds(LatencyP95, LatencyUnitsInSecond):F0} ms");
        sb.AppendLine($"LatencyP99: {ToMilliseconds(LatencyP99, LatencyUnitsInSecond):F0} ms");
        sb.Append($"LatencyP999: {ToMilliseconds(LatencyP999, LatencyUnitsInSecond):F0} ms");

        return sb.ToString();
    }

    /// <summary>
    /// Переводит значение задержек из исходных единиц в миллисекунды.
    /// </summary>
    /// <param name="value">Значение задержки в исходных единицах (заданных <see cref="LoadResult.LatencyUnitsInSecond"/>).</param>
    /// <param name="unitsInSecond">Количество исходных единиц в одной секунде (из <see cref="LoadResult.LatencyUnitsInSecond"/>).</param>
    /// <returns>Значение задержки в миллисекундах.</returns>
    private static double ToMilliseconds(double value, int unitsInSecond)
    {
        return value / unitsInSecond * 1000;
    }
}