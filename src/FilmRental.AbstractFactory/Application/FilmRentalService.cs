namespace FilmRental.AbstractFactory.Application;

using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Factories;

/// <summary>
/// Клиент паттерна «Абстрактная фабрика».
/// Сервис не знает конкретных классов продуктов и фабрик: он получает фабрику по языку
/// и работает только с абстракциями AudioTrack и SubtitleTrack.
/// </summary>
public sealed class FilmRentalService
{
    private readonly FilmCatalog _catalog;
    private readonly FilmFactoryProvider _factories;

    public FilmRentalService(FilmCatalog catalog, FilmFactoryProvider factories)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(factories);

        _catalog = catalog;
        _factories = factories;
    }

    /// <summary>Арендовать фильм в комплекте с дорожкой и субтитрами выбранного языка.</summary>
    public FilmPackage Rent(int filmId, Language language)
    {
        var film = _catalog.Get(filmId);
        var factory = _factories.Get(language);

        // Обе операции выполняет одна и та же фабрика, поэтому продукты
        // автоматически принадлежат одному языковому семейству.
        var audio = factory.CreateAudioTrack();
        var subtitles = factory.CreateSubtitleTrack();

        return new FilmPackage(film, audio, subtitles);
    }

    /// <summary>
    /// Сменить язык звуковой дорожки. Субтитры переключаются на тот же язык,
    /// потому что новый комплект снова собирает одна фабрика.
    /// </summary>
    public FilmPackage ChangeAudioLanguage(FilmPackage package, Language language)
    {
        ArgumentNullException.ThrowIfNull(package);
        return Rent(package.Film.Id, language);
    }

    /// <summary>
    /// Сменить язык субтитров. Звуковая дорожка переключается на тот же язык,
    /// что демонстрирует согласованность семейства продуктов.
    /// </summary>
    public FilmPackage ChangeSubtitleLanguage(FilmPackage package, Language language)
    {
        ArgumentNullException.ThrowIfNull(package);
        return Rent(package.Film.Id, language);
    }
}
