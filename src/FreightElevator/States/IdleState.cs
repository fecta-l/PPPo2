namespace FreightElevator.States;

/// <summary>Состояние «Покой»: лифт стоит на этаже и готов к работе.</summary>
public sealed class IdleState : IElevatorState
{
    public string Name => "Покой";

    public void CallTo(Elevator elevator, int floor)
    {
        if (!DomainRules.CheckFloor(elevator, floor))
        {
            return;
        }

        if (floor == elevator.CurrentFloor)
        {
            elevator.Write($"Лифт уже находится на этаже {floor}. Состояние: {Name}.");
            return;
        }

        if (elevator.PowerOutageHappens())
        {
            elevator.ChangeState(new NoPowerState());
            elevator.Write(
                "Отказ (вызвать на этаж): отключена электроэнергия. " +
                "Состояние: Нет питания.");
            return;
        }

        elevator.TargetFloor = floor;
        elevator.ChangeState(new MovingState());
        elevator.Write(
            $"Лифт начал движение с этажа {elevator.CurrentFloor} на этаж {floor}. " +
            "Состояние: Движение.");
    }

    public void Load(Elevator elevator, double weightKg)
    {
        if (!DomainRules.CheckWeight(elevator, weightKg, "загрузить"))
        {
            return;
        }

        elevator.CurrentLoadKg += weightKg;

        if (elevator.IsOverloaded)
        {
            elevator.ChangeState(new OverloadedState());
            elevator.Write(
                $"Загружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг превышает " +
                $"грузоподъёмность {elevator.CapacityKg} кг. Состояние: Перегружен.");
            return;
        }

        elevator.Write(
            $"Загружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг. " +
            "Состояние: Покой.");
    }

    public void Unload(Elevator elevator, double weightKg)
    {
        if (!DomainRules.CheckWeight(elevator, weightKg, "разгрузить"))
        {
            return;
        }

        if (weightKg > elevator.CurrentLoadKg)
        {
            elevator.Write("Отказ (разгрузить): нельзя разгрузить больше, чем находится в лифте.");
            return;
        }

        elevator.CurrentLoadKg -= weightKg;
        elevator.Write(
            $"Разгружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг. " +
            "Состояние: Покой.");
    }

    public void RestorePower(Elevator elevator) =>
        elevator.Write("Питание в норме: восстановление не требуется. Состояние: Покой.");
}
