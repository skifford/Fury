using Fury.Framework.Statistics.Models;

namespace Fury.Framework.Statistics.Realtime;

/// <summary>
/// Интерфейс обработчика для обработки срезов статистики в реальном времени.<br/>
/// Позволяет реагировать на поступающие данные о выполнении нагрузочного теста
/// (например, логировать, отправлять в системы мониторинга).
/// </summary>
public interface IRealtimeStatisticsHandler
{
    /// <summary>
    /// Асинхронно обрабатывает срез статистики, полученный в ходе выполнения нагрузочного теста.
    /// </summary>
    /// <param name="slice">Срез статистики (<see cref="StatisticsSlice"/>),
    /// содержащий метрики за определённый интервал.</param>
    /// <param name="cancellationToken">Токен отмены операции,
    /// позволяющий прервать обработку по внешнему сигналу.</param>
    /// <remarks>
    /// Реализация должна:<br/>
    /// - обрабатывать срез без блокирования основного потока (асинхронно);<br/>
    /// - корректно реагировать на отмену через <paramref name="cancellationToken"/>;<br/><br/>
    /// Примеры использования:<br/>
    /// - вывод в консоль;<br/>
    /// - запись в лог-файл;<br/>
    /// - отправка метрик в Prometheus/InfluxDB;<br/>
    /// - обновление дашборда в реальном времени.<br/>
    /// </remarks>
    Task HandleAsync(StatisticsSlice slice, CancellationToken cancellationToken);
}