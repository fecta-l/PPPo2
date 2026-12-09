namespace FilmRental.AbstractFactory.Application;

using FilmRental.AbstractFactory.Domain;

/// <summary>
/// Каталог фильмов кинопроката. Хранит карточки фильмов и не зависит от языка:
/// один и тот же фильм можно арендовать в любой доступной языковой версии.
/// </summary>
public sealed class FilmCatalog
{
    private readonly Dictionary<int, Film> _films;

    public FilmCatalog(IEnumerable<Film> films)
    {
        ArgumentNullException.ThrowIfNull(films);

        _films = new Dictionary<int, Film>();
        foreach (var film in films)
        {
            ArgumentNullException.ThrowIfNull(film);

            if (!_films.TryAdd(film.Id, film))
            {
                throw new ArgumentException(
                    $"Фильм с кодом {film.Id} уже есть в каталоге.", nameof(films));
            }
        }

        if (_films.Count == 0)
        {
            throw new ArgumentException("Каталог фильмов не должен быть пустым.", nameof(films));
        }
    }

    /// <summary>Все фильмы каталога, упорядоченные по коду.</summary>
    public IReadOnlyList<Film> All =>
        _films.Values.OrderBy(film => film.Id).ToArray();

    /// <summary>Найти фильм по коду или выбросить понятное исключение.</summary>
    public Film Get(int id) =>
        _films.TryGetValue(id, out var film)
            ? film
            : throw new KeyNotFoundException($"Фильм с кодом {id} не найден.");

    public bool TryGet(int id, out Film? film) => _films.TryGetValue(id, out film);

    /// <summary>Небольшой демонстрационный каталог для консольного приложения и тестов.</summary>
    public static FilmCatalog CreateDefault() => new(new[]
    {
        new Film(1, "Интерстеллар", 2014, "фантастика", 169, "12+"),
        new Film(2, "Шерлок Холмс", 2009, "детектив", 128, "12+"),
        new Film(3, "Амели", 2001, "комедия", 122, "16+"),
        new Film(4, "Матрица", 1999, "фантастика", 136, "16+"),
        new Film(5, "Гарри Поттер и философский камень", 2001, "фэнтези", 152, "6+")
    });
}
