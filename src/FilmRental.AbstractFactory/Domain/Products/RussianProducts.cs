namespace FilmRental.AbstractFactory.Domain.Products;

/// <summary>Русская звуковая дорожка: многоканальный дубляж студии «Мосфильм-дубляж».</summary>
public sealed class RussianAudioTrack : AudioTrack
{
    public RussianAudioTrack()
        : base(Language.Russian, "AC-3", channels: 6, bitrateKbps: 640)
    {
    }

    public override string Studio => "Мосфильм-дубляж";
}

/// <summary>Русские субтитры в формате SRT.</summary>
public sealed class RussianSubtitleTrack : SubtitleTrack
{
    public RussianSubtitleTrack()
        : base(Language.Russian, "SRT", forHearingImpaired: false)
    {
    }

    public override string Translator => "П. Петров";
}
