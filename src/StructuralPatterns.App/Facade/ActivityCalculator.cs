namespace StructuralPatterns.App.Facade;

/// <summary>
/// Класс подсистемы: коэффициент физической активности.
/// </summary>
public sealed class ActivityCalculator
{
    public double GetCoefficient(ActivityLevel level) => level switch
    {
        ActivityLevel.Low => 1.20,
        ActivityLevel.Medium => 1.55,
        ActivityLevel.High => 1.90,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Неизвестная активность.")
    };
}
