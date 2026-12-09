namespace FilmRental.AbstractFactory.Factories;

using FilmRental.AbstractFactory.Domain;

/// <summary>
/// Реестр конкретных фабрик. Позволяет выбрать фабрику по языку, не раскрывая
/// клиенту, какой именно класс фабрики будет создан.
/// </summary>
public sealed class FilmFactoryProvider
{
    private readonly Dictionary<Language, IFilmFactory> _factories;

    public FilmFactoryProvider(IEnumerable<IFilmFactory> factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        _factories = new Dictionary<Language, IFilmFactory>();
        foreach (var factory in factories)
        {
            ArgumentNullException.ThrowIfNull(factory);

            if (!_factories.TryAdd(factory.Language, factory))
            {
                throw new ArgumentException(
                    $"Фабрика для языка «{factory.Language}» уже зарегистрирована.",
                    nameof(factories));
            }
        }

        if (_factories.Count == 0)
        {
            throw new ArgumentException(
                "Для работы проката нужна хотя бы одна фабрика.", nameof(factories));
        }
    }

    /// <summary>Языки, для которых в системе есть фабрика.</summary>
    public IReadOnlyCollection<Language> AvailableLanguages =>
        _factories.Keys.OrderBy(language => language).ToArray();

    /// <summary>Получить фабрику выбранного языка.</summary>
    public IFilmFactory Get(Language language) =>
        _factories.TryGetValue(language, out var factory)
            ? factory
            : throw new ArgumentOutOfRangeException(
                nameof(language), language, $"Язык «{language}» не поддерживается.");

    public bool TryGet(Language language, out IFilmFactory? factory) =>
        _factories.TryGetValue(language, out factory);
}
