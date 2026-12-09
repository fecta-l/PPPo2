namespace FreightElevator.States;

/// <summary>Состояние «Нет питания»: электроэнергия отсутствует, работа запрещена.</summary>
public sealed class NoPowerState : IElevatorState
{
    public string Name => "Нет питания";

    public void CallTo(Elevator elevator, int floor) =>
        elevator.Write("Отказ (вызвать на этаж): нет питания.");

    public void Load(Elevator elevator, double weightKg) =>
        elevator.Write("Отказ (загрузить): нет питания.");

    public void Unload(Elevator elevator, double weightKg) =>
        elevator.Write("Отказ (разгрузить): нет питания.");

    public void RestorePower(Elevator elevator)
    {
        if (elevator.IsOverloaded)
        {
            elevator.ChangeState(new OverloadedState());
            elevator.Write("Подача энергии восстановлена. Состояние: Перегружен.");
            return;
        }

        elevator.ChangeState(new IdleState());
        elevator.Write("Подача энергии восстановлена. Состояние: Покой.");
    }
}
