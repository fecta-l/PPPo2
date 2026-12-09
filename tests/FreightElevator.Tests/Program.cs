using FreightElevator;

var tests = new (string Name, Action Body)[]
{
    ("Начальное состояние — «Покой»", () =>
    {
        var elevator = NewElevator();
        Equal("Покой", elevator.StateName);
        Equal(0.0, elevator.CurrentLoadKg);
    }),
    ("Вызов на другой этаж переводит лифт в «Движение»", () =>
    {
        var elevator = NewElevator();
        elevator.CallTo(5);
        Equal("Движение", elevator.StateName);
        Equal(5, elevator.TargetFloor);
    }),
    ("Во время движения загрузка запрещена", () =>
    {
        var elevator = NewElevator();
        elevator.CallTo(5);
        elevator.Load(100);
        Equal("Движение", elevator.StateName);
        Equal(0.0, elevator.CurrentLoadKg);
    }),
    ("После прибытия лифт оказывается на нужном этаже в состоянии «Покой»", () =>
    {
        var elevator = NewElevator();
        elevator.CallTo(5);
        elevator.Arrive();
        Equal("Покой", elevator.StateName);
        Equal(5, elevator.CurrentFloor);
    }),
    ("Превышение грузоподъёмности переводит лифт в «Перегружен»", () =>
    {
        var elevator = NewElevator(capacityKg: 500);
        elevator.Load(600);
        Equal("Перегружен", elevator.StateName);
        Equal(600.0, elevator.CurrentLoadKg);
    }),
    ("Перегруженный лифт не начинает движение", () =>
    {
        var elevator = NewElevator();
        elevator.Load(600);
        elevator.CallTo(3);
        Equal("Перегружен", elevator.StateName);
        Equal(1, elevator.CurrentFloor);
    }),
    ("Разгрузка возвращает лифт из «Перегружен» в «Покой»", () =>
    {
        var elevator = NewElevator();
        elevator.Load(600);
        elevator.Unload(200);
        Equal("Покой", elevator.StateName);
        Equal(400.0, elevator.CurrentLoadKg);
    }),
    ("Разгрузка без достаточной массы отклоняется", () =>
    {
        var elevator = NewElevator();
        elevator.Load(100);
        elevator.Unload(150);
        Equal(100.0, elevator.CurrentLoadKg);
        Equal("Покой", elevator.StateName);
    }),
    ("Отключение электроэнергии переводит лифт в «Нет питания»", () =>
    {
        var elevator = NewElevator(powerOutageProbability: 1.0, random: () => 0.0);
        elevator.CallTo(4);
        Equal("Нет питания", elevator.StateName);
        Equal(1, elevator.CurrentFloor);
    }),
    ("Без питания операции вызова, загрузки и разгрузки отклоняются", () =>
    {
        var elevator = NewElevator(powerOutageProbability: 1.0, random: () => 0.0);
        elevator.CallTo(4);
        elevator.Load(100);
        elevator.Unload(100);
        elevator.CallTo(2);
        Equal("Нет питания", elevator.StateName);
        Equal(0.0, elevator.CurrentLoadKg);
        Equal(1, elevator.CurrentFloor);
    }),
    ("Восстановление питания возвращает лифт в «Покой»", () =>
    {
        var elevator = NewElevator(powerOutageProbability: 1.0, random: () => 0.0);
        elevator.CallTo(4);
        elevator.RestorePower();
        Equal("Покой", elevator.StateName);
    }),
    ("Недопустимый номер этажа отклоняется", () =>
    {
        var elevator = NewElevator();
        elevator.CallTo(25);
        Equal("Покой", elevator.StateName);
    }),
    ("Вызов на текущий этаж не меняет состояние", () =>
    {
        var elevator = NewElevator();
        elevator.CallTo(1);
        Equal("Покой", elevator.StateName);
    }),
};

var failures = new List<string>();

foreach (var test in tests)
{
    try
    {
        test.Body();
        Console.WriteLine($"[OK] {test.Name}");
    }
    catch (Exception exception)
    {
        failures.Add($"{test.Name}: {exception.Message}");
        Console.WriteLine($"[FAIL] {test.Name}: {exception.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"Пройдено тестов: {tests.Length - failures.Count} из {tests.Length}.");

if (failures.Count > 0)
{
    Console.WriteLine("Ошибки:");
    foreach (var failure in failures)
    {
        Console.WriteLine($"  - {failure}");
    }
}

return failures.Count == 0 ? 0 : 1;

static Elevator NewElevator(
    double capacityKg = 500,
    double powerOutageProbability = 0.0,
    Func<double>? random = null) =>
    new(
        currentFloor: 1,
        capacityKg: capacityKg,
        powerOutageProbability: powerOutageProbability,
        output: TextWriter.Null,
        nextRandom: random ?? (() => 1.0));

static void Equal<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new Exception($"ожидалось «{expected}», получено «{actual}»");
    }
}
