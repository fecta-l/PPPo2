namespace FilmRental.AbstractFactory.Domain.Products;

/// <summary>Английская звуковая дорожка: оригинальная многоканальная дорожка в DTS.</summary>
public sealed class EnglishAudioTrack : AudioTrack
{
    public EnglishAudioTrack()
        : base(Language.English, "DTS", channels: 6, bitrateKbps: 768)
    {
    }

    public override string Studio => "Original";
}

/// <summary>Английские субтитры в формате ASS с пометками SDH.</summary>
public sealed class EnglishSubtitleTrack : SubtitleTrack
{
    public EnglishSubtitleTrack()
        : base(Language.English, "ASS", forHearingImpaired: true)
    {
    }

    public override string Translator => "Original";
}
