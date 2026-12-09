namespace StructuralPatterns.App.Facade;

using System.Text;

/// <summary>
/// Результат расчёта, который фасад возвращает клиенту.
/// </summary>
public sealed record CalorieReport(
    double Bmr,
    double AdjustedBmr,
    double ActivityCoefficient,
    double DailyNorm,
    string BodyTypeName,
    string ActivityName,
    string SexName)
{
    public string Describe()
    {
        var text = new StringBuilder();
        text.AppendLine($"Пол: {SexName}; тип телосложения: {BodyTypeName}; активность: {ActivityName}");
        text.AppendLine($"  Базовый обмен (BMR):          {Bmr:F1} ккал/сут");
        text.AppendLine($"  С поправкой на телосложение:  {AdjustedBmr:F1} ккал/сут");
        text.AppendLine($"  Коэффициент активности:       {ActivityCoefficient:F2}");
        text.Append($"  Суточная норма:               {DailyNorm:F0} ккал");
        return text.ToString();
    }
}
