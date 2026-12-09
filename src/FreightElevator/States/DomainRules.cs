namespace FreightElevator.States;

/// <summary>Общие проверки входных данных, используемые состояниями.</summary>
internal static class DomainRules
{
    public static bool CheckFloor(Elevator elevator, int floor)
    {
        if (floor < Elevator.MinFloor || floor > Elevator.MaxFloor)
        {
            elevator.Write(
                $"Отказ (вызвать на этаж): этаж должен быть от {Elevator.MinFloor} " +
                $"до {Elevator.MaxFloor}.");
            return false;
        }

        return true;
    }

    public static bool CheckWeight(Elevator elevator, double weightKg, string operation)
    {
        if (double.IsNaN(weightKg) || double.IsInfinity(weightKg) || weightKg <= 0)
        {
            elevator.Write($"Отказ ({operation}): масса должна быть положительным числом.");
            return false;
        }

        return true;
    }
}
