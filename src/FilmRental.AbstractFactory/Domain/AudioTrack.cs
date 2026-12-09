namespace FilmRental.AbstractFactory.Domain;

/// <summary>
/// Абстрактный продукт A — звуковая дорожка фильма.
/// Конкретные дорожки создаются конкретными фабриками и всегда относятся к одному языку.
/// </summary>
public abstract class AudioTrack
{
    protected AudioTrack(Language language, string format, int channels, int bitrateKbps)
    {
        Language = language;
        Format = format;
        Channels = channels;
        BitrateKbps = bitrateKbps;
    }

    public Language Language { get; }

    /// <summary>Формат кодирования, например AC-3, DTS или AAC.</summary>
    public string Format { get; }

    public int Channels { get; }

    public int BitrateKbps { get; }

    /// <summary>Студия, подготовившая дорожку. У каждой языковой семьи она своя.</summary>
    public abstract string Studio { get; }

    public string Description =>
        $"{Language.ToRussianName()} ({Language.ToCode()}), {Format}, " +
        $"каналы: {Channels}, {BitrateKbps} кбит/с, студия «{Studio}»";
}
