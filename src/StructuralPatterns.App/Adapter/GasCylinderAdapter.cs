namespace StructuralPatterns.App.Adapter;

/// <summary>
/// Адаптер объектов (Adapter). Реализует целевой интерфейс и хранит ссылку
/// на адаптируемый объект, делегируя ему работу. Клиент не знает о GasCylinder.
/// </summary>
public sealed class GasCylinderAdapter : IGasCylinder
{
    private readonly GasCylinder _cylinder;

    public GasCylinderAdapter(GasCylinder cylinder)
    {
        ArgumentNullException.ThrowIfNull(cylinder);
        _cylinder = cylinder;
    }

    /// <summary>Адаптируемый объект — удобно для демонстрации и тестов.</summary>
    public GasCylinder Adapted => _cylinder;

    public double CalculateDp(int T0, int dT) =>
        _cylinder.GetPressure(T0 + dT) - _cylinder.GetPressure(T0);

    public void ModifyMass(double dm)
    {
        if (_cylinder.Mass + dm < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dm), "Масса газа не может стать отрицательной.");
        }

        _cylinder.Mass += dm;
    }

    public string GetData() => _cylinder.ToString();
}
