namespace FilmRental.AbstractFactory.Factories;

using FilmRental.AbstractFactory.Domain;

/// <summary>
/// Абстрактная фабрика (участник AbstractFactory).
/// Создаёт семейство взаимосвязанных продуктов: звуковую дорожку и файл субтитров.
/// Одна конкретная фабрика всегда выпускает оба продукта на одном языке.
/// </summary>
public interface IFilmFactory
{
    /// <summary>Язык, на котором фабрика выпускает всю пару продуктов.</summary>
    Language Language { get; }

    /// <summary>Создать звуковую дорожку.</summary>
    AudioTrack CreateAudioTrack();

    /// <summary>Создать файл субтитров на том же языке, что и дорожка.</summary>
    SubtitleTrack CreateSubtitleTrack();
}
