namespace Fury;

/// <summary>
/// Абстрактный базовый тип для всех фаз нагрузочного тестирования.<br/>
/// Определяет обязательные параметры фазы: длительность, начальную и целевую нагрузку, сбор статистики.
/// </summary>
public abstract record LoadPhase
{
    /// <summary>
    /// Пользовательское название фазы для статистики и логов.
    /// </summary>
    ///  <value>
    /// Строка или null. Если null, имя генерируется автоматически на основе типа фазы.
    /// </value>
    public required string Name { get; init; }

    /// <summary>
    /// Название типа фазы для статистики и логов.
    /// </summary>
    public string TypeName => GetType().Name;

    /// <summary>
    /// Длительность фазы (например, 5 минут).
    /// </summary>
    public required TimeSpan Duration
    {
        get;
        init
        {
            if (value == TimeSpan.Zero || value.TotalNanoseconds < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Duration));
            }

            field = value;
        }
    }

    /// <summary>
    /// Начальное количество операций в секунду в начале фазы.
    /// </summary>
    public required int InitialOps { get; init; }

    /// <summary>
    /// Целевое количество операций в секунду к концу фазы.
    /// </summary>
    public required int TargetOps { get; init; }

    /// <summary>
    /// Признак необходимости сбора статистики во время фазы:<br/>
    /// - текущее значение операций в секунду;<br/>
    /// - перцентили задержек операций;<br/>
    /// - количество ошибок;<br/>
    /// - другие метрики на уровне операций.<br/>
    /// По умолчанию: true.
    /// </summary>
    public bool CollectStatistics { get; init; } = true;
}

/// <summary>
/// Фаза разогрева системы (обычно 1–2 секунды).
/// </summary>
public record WarmupPhase : LoadPhase;

/// <summary>
/// Фаза с плавным изменением нагрузки (рост или снижение).
/// </summary>
public record RampPhase : LoadPhase
{
    /// <summary>
    /// Количество шагов (интервалов), за которые нагрузка изменяется
    /// от <see cref="LoadPhase.InitialOps"/> до <see cref="LoadPhase.TargetOps"/>.<br/>
    /// Чем больше значение, тем плавнее рост/снижение операций в секунду.<br/>
    /// Пример: 10 шагов за 1 минуту → изменение OPS каждые 6 секунд.
    /// </summary>
    public required int StepsCount { get; init; }
}

/// <summary>
/// Фаза постоянной нагрузки на заданном уровне
/// (<see cref="LoadPhase.InitialOps"/> == <see cref="LoadPhase.TargetOps"/>).<br/>
/// </summary>
public record FlatPhase : LoadPhase;