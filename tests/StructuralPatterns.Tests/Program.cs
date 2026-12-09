using System.Text;
using StructuralPatterns.App.Adapter;
using StructuralPatterns.App.Facade;

Console.OutputEncoding = Encoding.UTF8;

var tests = new List<(string Name, Action Run)>
{
    ("Адаптер возвращает данные адаптируемого баллона", () =>
    {
        var adapter = new GasCylinderAdapter(NewCylinder());
        var data = adapter.GetData();

        Assert(data.StartsWith("Баллон:"), "строка должна начинаться с описания баллона");
        Assert(data.Contains("кПа"), "в строке должно быть давление");
        Assert(data.Contains("моль"), "в строке должно быть количество вещества");
    }),

    ("CalculateDp равен разности давлений при двух температурах", () =>
    {
        var cylinder = NewCylinder();
        var adapter = new GasCylinderAdapter(cylinder);

        var expected = cylinder.GetPressure(30) - cylinder.GetPressure(20);
        var actual = adapter.CalculateDp(20, 10);

        AssertNear(expected, actual, 1e-6, "изменение давления");
        Assert(actual > 0, "при нагреве давление должно расти");
    }),

    ("ModifyMass увеличивает массу и давление пропорционально", () =>
    {
        var cylinder = NewCylinder();
        var adapter = new GasCylinderAdapter(cylinder);
        var before = cylinder.GetPressure(20);

        adapter.ModifyMass(0.005);

        AssertNear(0.025, cylinder.Mass, 1e-12, "масса после добавления");
        AssertNear(before * 1.25, cylinder.GetPressure(20), 1e-6, "давление после добавления");
    }),

    ("ModifyMass не допускает отрицательную массу", () =>
    {
        var adapter = new GasCylinderAdapter(NewCylinder());
        Throws<ArgumentOutOfRangeException>(
            () => adapter.ModifyMass(-1),
            "отрицательная масса должна отклоняться");
    }),

    ("GasCylinder не считает давление ниже абсолютного нуля", () =>
    {
        Throws<ArgumentOutOfRangeException>(
            () => NewCylinder().GetPressure(-274),
            "температура ниже абсолютного нуля должна отклоняться");
    }),

    ("Конструктор баллона проверяет объём и молярную массу", () =>
    {
        Throws<ArgumentOutOfRangeException>(
            () => new GasCylinder(0, 0.02, 0.004),
            "нулевой объём должен отклоняться");
        Throws<ArgumentOutOfRangeException>(
            () => new GasCylinder(0.05, 0.02, 0),
            "нулевая молярная масса должна отклоняться");
    }),

    ("BMR мужчины считается по формуле Миффлина — Сан Жеора", () =>
    {
        var bmr = new CalorieCalculator().CalculateBmr(80, 180, 30, Sex.Male);
        AssertNear(1780, bmr, 1e-9, "BMR мужчины");
    }),

    ("BMR женщины считается по формуле Миффлина — Сан Жеора", () =>
    {
        var bmr = new CalorieCalculator().CalculateBmr(60, 165, 25, Sex.Female);
        AssertNear(1345.25, bmr, 1e-9, "BMR женщины");
    }),

    ("Коэффициенты активности соответствуют трём группам", () =>
    {
        var calculator = new ActivityCalculator();

        AssertNear(1.20, calculator.GetCoefficient(ActivityLevel.Low), 1e-12, "низкая активность");
        AssertNear(1.55, calculator.GetCoefficient(ActivityLevel.Medium), 1e-12, "средняя активность");
        AssertNear(1.90, calculator.GetCoefficient(ActivityLevel.High), 1e-12, "высокая активность");
    }),

    ("Типы телосложения задают разные поправочные коэффициенты", () =>
    {
        AssertNear(1.05, new Asthenic().MetabolismFactor, 1e-12, "астеник");
        AssertNear(1.00, new Normosthenic().MetabolismFactor, 1e-12, "нормостеник");
        AssertNear(0.95, new Hypersthenic().MetabolismFactor, 1e-12, "гиперстеник");
    }),

    ("Фасад рассчитывает суточную норму одной операцией", () =>
    {
        var report = NewFacade().Calculate(
            80, 180, 30, Sex.Male, ActivityLevel.Medium, new Normosthenic());

        AssertNear(1780, report.Bmr, 1e-9, "BMR");
        AssertNear(1780, report.AdjustedBmr, 1e-9, "BMR с поправкой");
        AssertNear(1.55, report.ActivityCoefficient, 1e-12, "коэффициент активности");
        AssertNear(2759, report.DailyNorm, 1e-9, "суточная норма");
    }),

    ("Астеник и гиперстеник получают разные нормы при равных данных", () =>
    {
        var facade = NewFacade();
        var asthenic = facade.Calculate(80, 180, 30, Sex.Male, ActivityLevel.Low, new Asthenic());
        var hypersthenic = facade.Calculate(80, 180, 30, Sex.Male, ActivityLevel.Low, new Hypersthenic());

        Assert(asthenic.DailyNorm > hypersthenic.DailyNorm,
            "у астеника норма должна быть выше, чем у гиперстеника");
    }),

    ("Отчёт фасада содержит все ключевые показатели", () =>
    {
        var report = NewFacade().Calculate(
            55, 165, 30, Sex.Female, ActivityLevel.Low, new Asthenic());
        var text = report.Describe();

        Assert(text.Contains("BMR"), "в отчёте должен быть BMR");
        Assert(text.Contains("Суточная норма"), "в отчёте должна быть суточная норма");
        Assert(text.Contains("астеник"), "в отчёте должен быть тип телосложения");
    }),

    ("Фасад выдаёт рекомендацию по калориям", () =>
    {
        var facade = NewFacade();
        var report = facade.Calculate(
            80, 180, 30, Sex.Male, ActivityLevel.Medium, new Normosthenic());
        var recommendation = facade.GetRecommendation(report);

        Assert(recommendation.Contains("2759"), "рекомендация должна содержать норму");
        Assert(recommendation.Contains("ккал/сут"), "рекомендация должна быть в ккал/сут");
    }),

    ("Фасад проверяет допустимые пределы параметров", () =>
    {
        var facade = NewFacade();

        Throws<ArgumentOutOfRangeException>(
            () => facade.Calculate(10, 180, 30, Sex.Male, ActivityLevel.Low, new Normosthenic()),
            "слишком маленький вес");
        Throws<ArgumentOutOfRangeException>(
            () => facade.Calculate(75, 50, 30, Sex.Male, ActivityLevel.Low, new Normosthenic()),
            "слишком маленький рост");
        Throws<ArgumentOutOfRangeException>(
            () => facade.Calculate(75, 180, 5, Sex.Male, ActivityLevel.Low, new Normosthenic()),
            "слишком маленький возраст");
    })
};

var passed = 0;
foreach (var (name, run) in tests)
{
    try
    {
        run();
        passed++;
        Console.WriteLine($"[OK]   {name}");
    }
    catch (Exception exception)
    {
        Console.WriteLine($"[FAIL] {name}");
        Console.WriteLine($"       {exception.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"Пройдено тестов: {passed} из {tests.Count}.");
return passed == tests.Count ? 0 : 1;

static GasCylinder NewCylinder() => new(volume: 0.05, mass: 0.020, molar: 0.004);

static CalorieFacade NewFacade() =>
    new(new CalorieCalculator(), new ActivityCalculator());

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertNear(double expected, double actual, double tolerance, string message)
{
    if (Math.Abs(expected - actual) > tolerance)
    {
        throw new InvalidOperationException(
            $"{message}: ожидалось {expected:F6}, получено {actual:F6}.");
    }
}

static void Throws<TException>(Action action, string message)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }
    catch (Exception exception)
    {
        throw new InvalidOperationException(
            $"{message}: получено {exception.GetType().Name}, " +
            $"ожидалось {typeof(TException).Name}.");
    }

    throw new InvalidOperationException(
        $"{message}: исключение {typeof(TException).Name} не было брошено.");
}
