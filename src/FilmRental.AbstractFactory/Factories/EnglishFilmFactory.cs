namespace FilmRental.AbstractFactory.Factories;

using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Domain.Products;

/// <summary>Конкретная фабрика англоязычного семейства продуктов.</summary>
public sealed class EnglishFilmFactory : IFilmFactory
{
    public Language Language => Language.English;

    public AudioTrack CreateAudioTrack() => new EnglishAudioTrack();

    public SubtitleTrack CreateSubtitleTrack() => new EnglishSubtitleTrack();
}
