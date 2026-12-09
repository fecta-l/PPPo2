using System.Text;
using FreightElevator;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Практическая работа №7. Шаблон «Состояние» ===");
Console.WriteLine("Вариант 3. Грузовой лифт");
Console.WriteLine();

// ------------------------------------------------------------------
Section("Сценарий 1. Движение лифта и запрет погрузки во время движения");
var elevator = new Elevator(currentFloor: 1, capacityKg: 500, powerOutageProbability: 0.0);
elevator.PrintState();

Console.WriteLine("Вызвать лифт на этаж 5.");
elevator.CallTo(5);
elevator.PrintState();

Console.WriteLine("Попытаться загрузить 100 кг во время движения.");
elevator.Load(100);
elevator.PrintState();

Console.WriteLine("Обработать прибытие лифта.");
elevator.Arrive();
elevator.PrintState();

// ------------------------------------------------------------------
Section("Сценарий 2. Перегрузка и возврат в состояние «Покой»");
Console.WriteLine("Загрузить 400 кг.");
elevator.Load(400);
elevator.PrintState();

Console.WriteLine("Загрузить ещё 150 кг.");
elevator.Load(150);
elevator.PrintState();

Console.WriteLine("Попытаться вызвать перегруженный лифт на этаж 3.");
elevator.CallTo(3);
elevator.PrintState();

Console.WriteLine("Разгрузить 100 кг.");
elevator.Unload(100);
elevator.PrintState();

Console.WriteLine("Вызвать лифт на этаж 3 и обработать прибытие.");
elevator.CallTo(3);
elevator.Arrive();
elevator.PrintState();
elevator.Unload(450);
elevator.PrintState();

// ------------------------------------------------------------------
Section("Сценарий 3. Отключение электроэнергии и восстановление питания");
var emergencyElevator = new Elevator(
    currentFloor: 1,
    capacityKg: 500,
    powerOutageProbability: 1.0,
    nextRandom: () => 0.0);
emergencyElevator.PrintState();

Console.WriteLine("Вызвать лифт на этаж 4 при вероятности отключения 1,0.");
emergencyElevator.CallTo(4);
emergencyElevator.PrintState();

Console.WriteLine("Попытаться загрузить 100 кг без питания.");
emergencyElevator.Load(100);
Console.WriteLine("Попытаться разгрузить 100 кг без питания.");
emergencyElevator.Unload(100);
Console.WriteLine("Попытаться вызвать лифт на этаж 2 без питания.");
emergencyElevator.CallTo(2);
emergencyElevator.PrintState();

Console.WriteLine("Восстановить подачу энергии.");
emergencyElevator.RestorePower();
emergencyElevator.PrintState();

Console.WriteLine();
Console.WriteLine("Результат: все состояния и переходы конечного автомата продемонстрированы.");

static void Section(string title)
{
    Console.WriteLine();
    Console.WriteLine($"--- {title} ---");
}
