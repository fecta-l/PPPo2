namespace FreightElevator.States;

/// <summary>Состояние «Перегружен»: масса груза больше грузоподъёмности.</summary>
public sealed class OverloadedState : IElevatorState
{
    public string Name => "Перегружен";

    public void CallTo(Elevator elevator, int floor) =>
        elevator.Write("Отказ (вызвать на этаж): лифт перегружен. Сначала разгрузите лифт.");

    public void Load(Elevator elevator, double weightKg)
    {
        if (!DomainRules.CheckWeight(elevator, weightKg, "загрузить"))
        {
            return;
        }

        elevator.CurrentLoadKg += weightKg;
        elevator.Write(
            $"Загружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг всё ещё превышает " +
            $"грузоподъёмность {elevator.CapacityKg} кг. Состояние: Перегружен.");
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

        if (elevator.IsOverloaded)
        {
            elevator.Write(
                $"Разгружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг. " +
                "Состояние: Перегружен.");
            return;
        }

        elevator.ChangeState(new IdleState());
        elevator.Write(
            $"Разгружено {weightKg} кг. Масса {elevator.CurrentLoadKg} кг. " +
            "Состояние: Покой.");
    }

    public void RestorePower(Elevator elevator) =>
        elevator.Write("Питание в норме: восстановление не требуется. Состояние: Перегружен.");
}
