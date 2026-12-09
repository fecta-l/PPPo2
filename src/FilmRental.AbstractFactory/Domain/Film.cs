namespace FilmRental.AbstractFactory.Domain;

/// <summary>
/// Фильм из каталога кинопроката. Сам по себе фильм не привязан к языку:
/// язык определяется комплектом, который собирает фабрика.
/// </summary>
public sealed record Film(
    int Id,
    string Title,
    int Year,
    string Genre,
    int DurationMinutes,
    string AgeRating)
{
    public string Describe() =>
        $"{Title} ({Year}), {Genre}, {DurationMinutes} мин, {AgeRating}";
}
