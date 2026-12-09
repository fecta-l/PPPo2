namespace StructuralPatterns.App.Presentation;

using System.Text;
using StructuralPatterns.App.Adapter;
using StructuralPatterns.App.Facade;

/// <summary>
/// Консольное представление: меню и два демонстрационных сценария.
/// </summary>
public sealed class ConsoleApplication
{
    private readonly CalorieFacade _calorieFacade;

    public ConsoleApplication(CalorieFacade calorieFacade)
    {
        ArgumentNullException.ThrowIfNull(calorieFacade);
        _calorieFacade = calorieFacade;
    }

    public void Run(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (args.Contains("--demo-adapter", StringComparer.OrdinalIgnoreCase))
        {
            RunAdapterDemo();
            return;
        }

        if (args.Contains("--demo-facade", StringComparer.OrdinalIgnoreCase))
        {
            RunFacadeDemo();
            return;
        }

        if (args.Contains("--demo", StringComparer.OrdinalIgnoreCase))
        {
            RunAdapterDemo();
            Console.WriteLine();
            RunFacadeDemo();
            Console.WriteLine();
            Console.WriteLine("Демонстрация завершена.");
            return;
        }

        RunInteractive();
    }

    private void RunInteractive()
    {
        while (true)
        {
            PrintMainHeader();
            Console.WriteLine("Меню:");
            Console.WriteLine("  1 — Адаптер: баллон с газом");
            Console.WriteLine("  2 — Фасад: суточная норма калорий");
            Console.WriteLine("  0 — выход");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    RunAdapterDemo();
                    break;
                case "2":
                    RunFacadeDemo();
                    break;
                case "0":
                    Console.WriteLine("До свидания!");
                    return;
                default:
                    Console.WriteLine("Неизвестное действие. Введите 0, 1 или 2.");
                    break;
            }

            Console.WriteLine();
        }
    }

    // ------------------------------------------------------------------
    // демонстрация адаптера
    // ------------------------------------------------------------------

    private static void RunAdapterDemo()
    {
        PrintSection(
            "АДАПТЕР ОБЪЕКТОВ",
            "Целевой интерфейс IGasCylinder, адаптируемый класс GasCylinder");

        var cylinder = new GasCylinder(volume: 0.05, mass: 0.020, molar: 0.004);
        IGasCylinder target = new GasCylinderAdapter(cylinder);

        Console.WriteLine("Исходные данные:");
        Console.WriteLine("  " + target.GetData());
        Console.WriteLine();

        var dp = target.CalculateDp(T0: 20, dT: 10);
        Console.WriteLine(
            $"Изменение давления при нагреве с 20 до 30 °C: {dp / 1000:F1} кПа");

        target.ModifyMass(0.005);
        Console.WriteLine();
        Console.WriteLine("После добавления 0,005 кг газа:");
        Console.WriteLine("  " + target.GetData());
        Console.WriteLine($"Количество вещества: {cylinder.AmountOfMatter():F3} моль");

        try
        {
            target.ModifyMass(-1);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine($"Ожидаемый отказ: {exception.Message}");
        }
    }

    // ------------------------------------------------------------------
    // демонстрация фасада
    // ------------------------------------------------------------------

    private void RunFacadeDemo()
    {
        PrintSection(
            "ФАСАД",
            "Один вызов CalorieFacade скрывает расчёт BMR, активности и типа телосложения");

        var profiles = new (string Label, double Weight, double Height, int Age,
            Sex Sex, ActivityLevel Activity, BodyType BodyType)[]
        {
            ("Мужчина 25 лет, нормостеник", 75, 180, 25, Sex.Male, ActivityLevel.Medium, new Normosthenic()),
            ("Женщина 30 лет, астеник", 55, 165, 30, Sex.Female, ActivityLevel.Low, new Asthenic()),
            ("Мужчина 40 лет, гиперстеник", 100, 190, 40, Sex.Male, ActivityLevel.High, new Hypersthenic())
        };

        foreach (var profile in profiles)
        {
            Console.WriteLine(
                $"--- {profile.Label}: вес {profile.Weight:F0} кг, рост {profile.Height:F0} см, " +
                $"возраст {profile.Age} ---");

            var report = _calorieFacade.Calculate(
                profile.Weight,
                profile.Height,
                profile.Age,
                profile.Sex,
                profile.Activity,
                profile.BodyType);

            Console.WriteLine(report.Describe());
            Console.WriteLine("  " + _calorieFacade.GetRecommendation(report));
            Console.WriteLine();
        }

        try
        {
            _calorieFacade.Calculate(75, 50, 25, Sex.Male, ActivityLevel.Medium, new Normosthenic());
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Ожидаемый отказ: рост 50 см не проходит проверку фасада.");
        }
    }

    // ------------------------------------------------------------------
    // оформление
    // ------------------------------------------------------------------

    private static void PrintMainHeader()
    {
        Console.WriteLine(new string('=', 78));
        Console.WriteLine("  СТРУКТУРНЫЕ ПАТТЕРНЫ: АДАПТЕР И ФАСАД");
        Console.WriteLine(new string('=', 78));
        Console.WriteLine("  Адаптер: баллон с газом (адаптер объектов)");
        Console.WriteLine("  Фасад:   расчёт суточной нормы калорий");
        Console.WriteLine();
    }

    private static void PrintSection(string title, string subtitle)
    {
        Console.WriteLine(new string('=', 78));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 78));
        Console.WriteLine(subtitle);
        Console.WriteLine();
    }
}
