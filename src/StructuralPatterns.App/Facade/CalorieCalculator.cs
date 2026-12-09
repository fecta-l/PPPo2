namespace StructuralPatterns.App.Facade;

/// <summary>
/// Класс подсистемы: расчёт базового обмена веществ по формуле Миффлина — Сан Жеора.
/// </summary>
public sealed class CalorieCalculator
{
    public double CalculateBmr(double weightKg, double heightCm, int age, Sex sex)
    {
        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Вес должен быть положительным.");
        }

        if (heightCm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(heightCm), "Рост должен быть положительным.");
        }

        if (age <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Возраст должен быть положительным.");
        }

        var baseValue = 10 * weightKg + 6.25 * heightCm - 5 * age;
        return sex == Sex.Male ? baseValue + 5 : baseValue - 161;
    }
}
