namespace FilmRental.AbstractFactory.Application;

using System.Text;
using FilmRental.AbstractFactory.Domain;

/// <summary>
/// Готовый комплект проката: карточка фильма, звуковая дорожка и субтитры.
/// Конструктор проверяет главный инвариант системы — языки дорожки и субтитров совпадают.
/// </summary>
public sealed class FilmPackage
{
    public FilmPackage(Film film, AudioTrack audio, SubtitleTrack subtitles)
    {
        ArgumentNullException.ThrowIfNull(film);
        ArgumentNullException.ThrowIfNull(audio);
        ArgumentNullException.ThrowIfNull(subtitles);

        if (audio.Language != subtitles.Language)
        {
            throw new InvalidOperationException(
                $"Нельзя собрать комплект: дорожка на языке «{audio.Language}», " +
                $"а субтитры — на языке «{subtitles.Language}».");
        }

        Film = film;
        Audio = audio;
        Subtitles = subtitles;
    }

    public Film Film { get; }

    public AudioTrack Audio { get; }

    public SubtitleTrack Subtitles { get; }

    /// <summary>Язык всего комплекта (он же язык каждого продукта).</summary>
    public Language Language => Audio.Language;

    public string Describe()
    {
        var text = new StringBuilder();
        text.AppendLine($"Фильм: {Film.Describe()}");
        text.AppendLine($"  Звуковая дорожка: {Audio.Description}");
        text.AppendLine($"  Субтитры:         {Subtitles.Description}");
        text.Append(
            $"  Язык комплекта:   {Language.ToRussianName()} ({Language.ToCode()}) — " +
            "дорожка и субтитры совпадают.");
        return text.ToString();
    }
}
