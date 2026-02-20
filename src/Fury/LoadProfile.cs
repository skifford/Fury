namespace Fury;

/// <summary>
/// Профиль нагрузки — неизменяемая конфигурация последовательности фаз нагрузочного теста.<br/>
/// Определяет порядок и параметры выполнения фаз (разогрев, рост нагрузки, стабильная фаза и т. д.).
/// </summary>
public sealed record LoadProfile
{
    /// <summary>
    /// Коллекция фаз нагрузки, упорядоченных по последовательности выполнения.
    /// </summary>
    public IReadOnlyList<LoadPhase> Phases { get; private init; }

    private LoadProfile(IEnumerable<LoadPhase> phases)
    {
        ArgumentNullException.ThrowIfNull(phases);
        var loadPhases = phases as LoadPhase[] ?? phases.ToArray();
        ArgumentOutOfRangeException.ThrowIfZero(loadPhases.Length);
        Phases = loadPhases;
    }

    /// <summary>
    /// Создаёт профиль нагрузки из заданной последовательности фаз.
    /// </summary>
    /// <param name="phases">Фазы нагрузки, которые составят профиль.</param>
    /// <returns>Новый экземпляр <see cref="LoadProfile"/> с указанной последовательностью фаз.</returns>
    /// <exception cref="ArgumentNullException">Если <paramref name="phases"/> равно null.</exception>
    public static LoadProfile Create(IEnumerable<LoadPhase> phases) => new(phases);
}