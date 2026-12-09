namespace StructuralPatterns.App.Facade;

public enum Sex
{
    Male = 1,
    Female = 2
}

public enum ActivityLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}

public static class FacadeNames
{
    public static string ToRussianName(this Sex sex) => sex switch
    {
        Sex.Male => "мужской",
        Sex.Female => "женский",
        _ => throw new ArgumentOutOfRangeException(nameof(sex), sex, "Неизвестный пол.")
    };

    public static string ToRussianName(this ActivityLevel level) => level switch
    {
        ActivityLevel.Low => "низкая",
        ActivityLevel.Medium => "средняя",
        ActivityLevel.High => "высокая",
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Неизвестная активность.")
    };
}
