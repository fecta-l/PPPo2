namespace FilmRental.AbstractFactory.Factories;

using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Domain.Products;

/// <summary>Конкретная фабрика русскоязычного семейства продуктов.</summary>
public sealed class RussianFilmFactory : IFilmFactory
{
    public Language Language => Language.Russian;

    public AudioTrack CreateAudioTrack() => new RussianAudioTrack();

    public SubtitleTrack CreateSubtitleTrack() => new RussianSubtitleTrack();
}
