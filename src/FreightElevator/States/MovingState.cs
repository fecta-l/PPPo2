namespace FreightElevator.States;

/// <summary>Состояние «Движение»: лифт перемещается на заданный этаж.</summary>
public sealed class MovingState : IElevatorState
{
    public string Name => "Движение";

    public void CallTo(Elevator elevator, int floor) =>
        elevator.Write(
            "Отказ (вызвать на этаж): лифт уже движется. " +
            "Новый этаж можно задать после прибытия.");

    public void Load(Elevator elevator, double weightKg) =>
        elevator.Write("Отказ (загрузить): во время движения загрузка запрещена.");

    public void Unload(Elevator elevator, double weightKg) =>
        elevator.Write("Отказ (разгрузить): во время движения разгрузка запрещена.");

    public void RestorePower(Elevator elevator) =>
        elevator.Write("Питание в норме: восстановление не требуется. Состояние: Движение.");
}
