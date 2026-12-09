namespace StructuralPatterns.App.Adapter;

/// <summary>
/// Целевой интерфейс (Target). Именно с ним работает клиент.
/// Методы названы так, как требует индивидуальное задание.
/// </summary>
public interface IGasCylinder
{
    /// <summary>Изменение давления при изменении температуры с T0 на dT, Па.</summary>
    double CalculateDp(int T0, int dT);

    /// <summary>Изменить массу газа в баллоне на величину dm, кг.</summary>
    void ModifyMass(double dm);

    /// <summary>Строка с данными об объекте.</summary>
    string GetData();
}
