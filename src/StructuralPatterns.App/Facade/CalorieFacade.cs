namespace StructuralPatterns.App.Facade;

/// <summary>
/// Фасад подсистемы расчёта калорий. Клиент вызывает один метод и получает
/// готовый отчёт, не зная о CalorieCalculator, ActivityCalculator и типах телосложения.
/// </summary>
public sealed class CalorieFacade
{
    private readonly CalorieCalculator _calculator;
    private readonly ActivityCalculator _activity;

    public CalorieFacade(CalorieCalculator calculator, ActivityCalculator activity)
    {
        ArgumentNullException.ThrowIfNull(calculator);
        ArgumentNullException.ThrowIfNull(activity);

        _calculator = calculator;
        _activity = activity;
    }

    public CalorieReport Calculate(
        double weightKg,
        double heightCm,
        int age,
        Sex sex,
        ActivityLevel activity,
        BodyType bodyType)
    {
        Validate(weightKg, heightCm, age, bodyType);

        var bmr = _calculator.CalculateBmr(weightKg, heightCm, age, sex);
        var adjusted = bmr * bodyType.MetabolismFactor;
        var coefficient = _activity.GetCoefficient(activity);
        var dailyNorm = Math.Round(adjusted * coefficient, 0, MidpointRounding.AwayFromZero);

        return new CalorieReport(
            bmr,
            adjusted,
            coefficient,
            dailyNorm,
            bodyType.Name,
            activity.ToRussianName(),
            sex.ToRussianName());
    }

    /// <summary>Готовая рекомендация — ещё одна операция фасада.</summary>
    public string GetRecommendation(CalorieReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var loss = Math.Round(report.DailyNorm * 0.85);
        var gain = Math.Round(report.DailyNorm * 1.15);
        return $"Для поддержания веса: {report.DailyNorm:F0} ккал/сут; " +
               $"для снижения: {loss:F0} ккал/сут; для набора: {gain:F0} ккал/сут.";
    }

    private static void Validate(double weightKg, double heightCm, int age, BodyType bodyType)
    {
        ArgumentNullException.ThrowIfNull(bodyType);

        if (weightKg is < 20 or > 300)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Вес должен быть в диапазоне 20–300 кг.");
        }

        if (heightCm is < 100 or > 250)
        {
            throw new ArgumentOutOfRangeException(nameof(heightCm), "Рост должен быть в диапазоне 100–250 см.");
        }

        if (age is < 10 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Возраст должен быть в диапазоне 10–100 лет.");
        }
    }
}
