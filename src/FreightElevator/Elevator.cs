using FreightElevator.States;

namespace FreightElevator;

/// <summary>
/// Конечный автомат (контекст) «Грузовой лифт». Хранит текущее состояние
/// и передаёт ему обработку операций.
/// </summary>
public sealed class Elevator
{
    public const int MinFloor = 1;
    public const int MaxFloor = 20;

    private readonly TextWriter _output;
    private readonly Func<double> _nextRandom;

    public Elevator(
        int currentFloor,
        double capacityKg,
        double powerOutageProbability,
        TextWriter? output = null,
        Func<double>? nextRandom = null)
    {
        if (currentFloor < MinFloor || currentFloor > MaxFloor)
        {
            throw new ArgumentOutOfRangeException(
                nameof(currentFloor),
                $"Этаж должен быть в диапазоне от {MinFloor} до {MaxFloor}.");
        }

        if (capacityKg <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacityKg),
                "Грузоподъёмность должна быть положительной.");
        }

        if (powerOutageProbability < 0 || powerOutageProbability > 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(powerOutageProbability),
                "Вероятность отключения электроэнергии должна быть от 0 до 1.");
        }

        CurrentFloor = currentFloor;
        TargetFloor = currentFloor;
        CapacityKg = capacityKg;
        PowerOutageProbability = powerOutageProbability;
        _output = output ?? Console.Out;
        _nextRandom = nextRandom ?? Random.Shared.NextDouble;
        State = new IdleState();
    }

    public int CurrentFloor { get; internal set; }

    public int TargetFloor { get; internal set; }

    public double CapacityKg { get; }

    public double CurrentLoadKg { get; internal set; }

    public double PowerOutageProbability { get; }

    public IElevatorState State { get; internal set; }

    public string StateName => State.Name;

    public bool IsOverloaded => CurrentLoadKg > CapacityKg;

    public void CallTo(int floor) => State.CallTo(this, floor);

    public void Load(double weightKg) => State.Load(this, weightKg);

    public void Unload(double weightKg) => State.Unload(this, weightKg);

    public void RestorePower() => State.RestorePower(this);

    /// <summary>Событие завершения движения: лифт оказывается на заданном этаже.</summary>
    public void Arrive()
    {
        if (State is not MovingState)
        {
            Write("Прибытие не обработано: лифт не находится в движении.");
            return;
        }

        CurrentFloor = TargetFloor;
        ChangeState(new IdleState());
        Write($"Лифт прибыл на этаж {CurrentFloor}. Состояние: {StateName}.");
    }

    public void ChangeState(IElevatorState state) => State = state;

    public void PrintState() =>
        Write(
            $"Текущее состояние: {StateName}; этаж {CurrentFloor}; " +
            $"масса {CurrentLoadKg} кг из {CapacityKg} кг.");

    internal bool PowerOutageHappens() => _nextRandom() < PowerOutageProbability;

    internal void Write(string message) => _output.WriteLine(message);
}
