namespace FreightElevator.States;

/// <summary>
/// Состояние конечного автомата. Для каждого состояния создаётся отдельный
/// класс с собственной реализацией операций.
/// </summary>
public interface IElevatorState
{
    string Name { get; }

    void CallTo(Elevator elevator, int floor);

    void Load(Elevator elevator, double weightKg);

    void Unload(Elevator elevator, double weightKg);

    void RestorePower(Elevator elevator);
}
