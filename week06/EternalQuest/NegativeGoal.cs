using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, string points)
        : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        // Negative goals remain active so bad habits can continue to be tracked
    }

    public override int CalculatePoints()
    {
        return -base.CalculatePoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetShortName()} ({GetDescription()}) -- Penalty: -{GetPointsString()} points";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetShortName()},{GetDescription()},{GetPointsString()}";
    }
}