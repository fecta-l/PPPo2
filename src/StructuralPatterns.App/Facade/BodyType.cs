namespace StructuralPatterns.App.Facade;

/// <summary>
/// Абстрактный класс подсистемы «тип телосложения».
/// Каждый наследник задаёт название и поправочный коэффициент обмена веществ.
/// </summary>
public abstract class BodyType
{
    public abstract string Name { get; }

    public abstract string Description { get; }

    /// <summary>Поправка к базовому обмену веществ.</summary>
    public abstract double MetabolismFactor { get; }
}

public sealed class Asthenic : BodyType
{
    public override string Name => "астеник";

    public override string Description => "тонкокостный, ускоренный обмен веществ";

    public override double MetabolismFactor => 1.05;
}

public sealed class Normosthenic : BodyType
{
    public override string Name => "нормостеник";

    public override string Description => "пропорциональное телосложение";

    public override double MetabolismFactor => 1.00;
}

public sealed class Hypersthenic : BodyType
{
    public override string Name => "гиперстеник";

    public override string Description => "ширококостный, замедленный обмен веществ";

    public override double MetabolismFactor => 0.95;
}
