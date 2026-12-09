namespace FilmRental.AbstractFactory.Domain;

/// <summary>
/// Абстрактный продукт B — файл субтитров.
/// Фабрика обязана создать субтитры на том же языке, что и звуковую дорожку.
/// </summary>
public abstract class SubtitleTrack
{
    protected SubtitleTrack(Language language, string format, bool forHearingImpaired)
    {
        Language = language;
        Format = format;
        ForHearingImpaired = forHearingImpaired;
    }

    public Language Language { get; }

    /// <summary>Формат файла субтитров, например SRT, ASS или VTT.</summary>
    public string Format { get; }

    /// <summary>Признак версии для людей с нарушениями слуха (SDH).</summary>
    public bool ForHearingImpaired { get; }

    /// <summary>Переводчик или источник субтитров.</summary>
    public abstract string Translator { get; }

    public string Description =>
        $"{Language.ToRussianName()} ({Language.ToCode()}), {Format}" +
        (ForHearingImpaired ? ", SDH" : string.Empty) +
        $", переводчик: {Translator}";
}
