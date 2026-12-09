namespace StructuralPatterns.App.Composition;

using StructuralPatterns.App.Facade;
using StructuralPatterns.App.Presentation;

/// <summary>
/// Композиционный корень. Создаёт подсистему расчёта калорий и фасад.
/// </summary>
public static class AppComposition
{
    public static ConsoleApplication Create()
    {
        var calorieFacade = new CalorieFacade(
            new CalorieCalculator(),
            new ActivityCalculator());

        return new ConsoleApplication(calorieFacade);
    }
}
