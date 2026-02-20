namespace Fury;

/// <summary>
/// Строитель для создания профиля нагрузки <see cref="LoadProfile"/> из последовательности фаз.
/// </summary>
public sealed class LoadProfileBuilder
{
    private readonly List<LoadPhase> _phases = [];

    /// <summary>
    /// Создаёт итоговый профиль нагрузки из накопленных фаз.
    /// </summary>
    /// <returns>Готовый <see cref="LoadProfile"/>.</returns>
    public LoadProfile Build() => LoadProfile.Create(_phases);

    /// <summary>
    /// Добавляет фазу разогрева системы.
    /// </summary>
    /// <param name="duration">Длительность фазы.</param>
    /// <param name="targetOps">Целевая нагрузка на протяжении всей фазы.</param>
    /// <param name="name">Пользовательское название фазы.</param>
    /// <param name="collectStatistics">Признак необходимости сбора статистики, по умолчанию false.</param>
    /// <returns>Текущий строитель для продолжения цепочки вызовов.</returns>
    /// <remarks>
    /// Назначение фазы:<br/>
    /// - прогрев JIT‑компилятора;<br/>
    /// - заполнение кэшей (БД, API);<br/>
    /// - инициализация пулов (клиентов, соединений).<br/>
    /// </remarks>
    public LoadProfileBuilder AddWarmupPhase(
        TimeSpan duration,
        int targetOps,
        string? name = null,
        bool collectStatistics = false)
    {
        _phases.Add(new WarmupPhase
        {
            Name = name ?? nameof(WarmupPhase),
            Duration = duration,
            InitialOps = GetPreviousPhaseTargetOpsOrDefault(targetOps),
            TargetOps = targetOps,
            CollectStatistics = collectStatistics
        });

        return this;
    }

    /// <summary>
    /// Добавляет фазу плавного роста нагрузки.
    /// </summary>
    /// <param name="duration">Длительность фазы.</param>
    /// <param name="targetOps">Целевая нагрузка в конце фазы.</param>
    /// <param name="stepsCount">Количество шагов изменения нагрузки
    /// (по умолчанию - количество секунд длительности фазы).</param>
    /// <param name="name">Пользовательское название фазы.</param>
    /// <returns>Текущий строитель для продолжения цепочки вызовов.</returns>
    /// <remarks>
    /// Назначение фазы: избежать шока для системы, дать ей адаптироваться к возрастающей нагрузке.<br/>
    /// Обычно используется перед длительными нагрузочными тестами.<br/>
    /// </remarks>
    public LoadProfileBuilder AddRampUpPhase(
        TimeSpan duration,
        int targetOps,
        int? stepsCount = null,
        string? name = null)
    {
        stepsCount ??= (int)duration.TotalSeconds;
        stepsCount = stepsCount < 1 ? 1 : stepsCount;

        _phases.Add(new RampPhase
        {
            Name = name ?? nameof(RampPhase).Replace("Ramp", "RampUp"),
            Duration = duration,
            InitialOps = GetPreviousPhaseTargetOpsOrDefault(),
            TargetOps = targetOps,
            StepsCount = (int)stepsCount
        });

        return this;
    }

    /// <summary>
    /// Добавляет фазу плавного снижения нагрузки.
    /// </summary>
    /// <param name="duration">Длительность фазы.</param>
    /// <param name="targetOps">Целевая нагрузка в конце фазы.</param>
    /// <param name="stepsCount">Количество шагов изменения нагрузки
    /// (по умолчанию - количество секунд длительности фазы).</param>
    /// <param name="name">Пользовательское название фазы.</param>
    /// <returns>Текущий строитель для продолжения цепочки вызовов.</returns>
    /// <remarks>
    /// Назначение фазы: наблюдение за восстановлением системы после пиковых или длительных нагрузок.<br/>
    /// Позволяет выявить проблемы с освобождением ресурсов.<br/>
    /// </remarks>
    public LoadProfileBuilder AddRampDownPhase(
        TimeSpan duration,
        int targetOps,
        int? stepsCount = null,
        string? name = null)
    {
        stepsCount ??= (int)duration.TotalSeconds;
        stepsCount = stepsCount < 1 ? 1 : stepsCount;

        _phases.Add(new RampPhase
        {
            Name = name ?? nameof(RampPhase).Replace("Ramp", "RampDown"),
            Duration = duration,
            InitialOps = GetPreviousPhaseTargetOpsOrThrow(),
            TargetOps = targetOps,
            StepsCount = (int)stepsCount
        });

        return this;
    }

    /// <summary>
    /// Добавляет фазу постоянной нагрузки.
    /// </summary>
    /// <param name="duration">Длительность фазы.</param>
    /// <param name="targetOps">Нагрузка на протяжении всей фазы.</param>
    /// <param name="name">Пользовательское название фазы.</param>
    /// <returns>Текущий строитель для продолжения цепочки вызовов.</returns>
    /// <remarks>
    /// Назначение фазы: измерение стабильности системы на уровне операций:<br/>
    /// - задержка операций (P50, P99);<br/>
    /// - количество ошибок операций;<br/>
    /// - потребление ресурсов (CPU, память) при заданном уровне операций в секунду.<br/>
    /// Подходит для долгосрочных тестов (от 5 минут).<br/>
    /// </remarks>
    public LoadProfileBuilder AddFlatPhase(
        TimeSpan duration,
        int targetOps,
        string? name = null)
    {
        _phases.Add(new FlatPhase
        {
            Name = name ?? nameof(FlatPhase),
            Duration = duration,
            InitialOps = targetOps,
            TargetOps = targetOps
        });

        return this;
    }

    private int GetPreviousPhaseTargetOpsOrDefault(int @default = 0) => _phases.LastOrDefault()?.TargetOps ?? @default;

    private int GetPreviousPhaseTargetOpsOrThrow()
    {
        if (_phases.Count == 0)
        {
            throw new InvalidOperationException("No previous phases for initial ops.");
        }

        return _phases.Last().TargetOps;
    }
}