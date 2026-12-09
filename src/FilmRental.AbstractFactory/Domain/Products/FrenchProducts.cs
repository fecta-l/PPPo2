namespace FilmRental.AbstractFactory.Domain.Products;

/// <summary>Французская звуковая дорожка: стереофонический дубляж студии Studio de Paris.</summary>
public sealed class FrenchAudioTrack : AudioTrack
{
    public FrenchAudioTrack()
        : base(Language.French, "AAC", channels: 2, bitrateKbps: 256)
    {
    }

    public override string Studio => "Studio de Paris";
}

/// <summary>Французские субтитры в формате WebVTT.</summary>
public sealed class FrenchSubtitleTrack : SubtitleTrack
{
    public FrenchSubtitleTrack()
        : base(Language.French, "VTT", forHearingImpaired: false)
    {
    }

    public override string Translator => "M. Dubois";
}
