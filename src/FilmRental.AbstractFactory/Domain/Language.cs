namespace FilmRental.AbstractFactory.Domain;

/// <summary>
/// Язык, на котором поставляется комплект фильма: звуковая дорожка и субтитры.
/// </summary>
public enum Language
{
    Russian = 1,
    English = 2,
    French = 3
}

public static class LanguageExtensions
{
    /// <summary>Название языка для вывода пользователю.</summary>
    public static string ToRussianName(this Language language) => language switch
    {
        Language.Russian => "русский",
        Language.English => "английский",
        Language.French => "французский",
        _ => throw new ArgumentOutOfRangeException(
            nameof(language), language, "Неизвестный язык.")
    };

    /// <summary>Короткий код языка, который обычно указывают в характеристиках фильма.</summary>
    public static string ToCode(this Language language) => language switch
    {
        Language.Russian => "RU",
        Language.English => "EN",
        Language.French => "FR",
        _ => throw new ArgumentOutOfRangeException(
            nameof(language), language, "Неизвестный язык.")
    };
}
