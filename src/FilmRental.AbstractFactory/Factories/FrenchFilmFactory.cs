namespace FilmRental.AbstractFactory.Factories;

using FilmRental.AbstractFactory.Domain;
using FilmRental.AbstractFactory.Domain.Products;

/// <summary>Конкретная фабрика франкоязычного семейства продуктов.</summary>
public sealed class FrenchFilmFactory : IFilmFactory
{
    public Language Language => Language.French;

    public AudioTrack CreateAudioTrack() => new FrenchAudioTrack();

    public SubtitleTrack CreateSubtitleTrack() => new FrenchSubtitleTrack();
}
