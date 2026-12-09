namespace StructuralPatterns.App.Adapter;

/// <summary>
/// Адаптируемый класс (Adaptee). У него удобный «физический» интерфейс,
/// но он не реализует целевой интерфейс IGasCylinder.
/// По заданию для адаптера объектов атрибуты оформлены автоматическими свойствами.
/// </summary>
public sealed class GasCylinder
{
    public const double UniversalGasConstant = 8.314462618;

    public GasCylinder(double volume, double mass, double molar)
    {
        if (volume <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(volume), "Объём должен быть положительным.");
        }

        if (mass < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mass), "Масса не может быть отрицательной.");
        }

        if (molar <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(molar), "Молярная масса должна быть положительной.");
        }

        Volume = volume;
        Mass = mass;
        Molar = molar;
    }

    /// <summary>Объём баллона, м³.</summary>
    public double Volume { get; set; }

    /// <summary>Масса газа, кг.</summary>
    public double Mass { get; set; }

    /// <summary>Молярная масса газа, кг/моль.</summary>
    public double Molar { get; set; }

    /// <summary>Давление идеального газа при заданной температуре, Па.</summary>
    public double GetPressure(int temperatureCelsius)
    {
        if (temperatureCelsius < -273)
        {
            throw new ArgumentOutOfRangeException(
                nameof(temperatureCelsius), "Температура ниже абсолютного нуля.");
        }

        if (Volume <= 0 || Molar <= 0 || Mass < 0)
        {
            throw new InvalidOperationException("Параметры баллона должны быть положительными.");
        }

        var kelvin = temperatureCelsius + 273.15;
        return Mass / Molar * UniversalGasConstant * kelvin / Volume;
    }

    /// <summary>Количество вещества, моль.</summary>
    public double AmountOfMatter() => Mass / Molar;

    public override string ToString() =>
        $"Баллон: объём {Volume:F3} м³, масса {Mass:F3} кг, " +
        $"молярная масса {Molar:F3} кг/моль, " +
        $"количество вещества {AmountOfMatter():F3} моль, " +
        $"давление при 20 °C {GetPressure(20) / 1000:F1} кПа";
}
