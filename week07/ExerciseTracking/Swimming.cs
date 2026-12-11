using System;

public class Swimming : Activity
{
    private const double LapLengthInMeters = 50;
    private const double MilesPerKilometer = 0.62;

    private int _laps;

    public Swimming(DateTime date, int minutes, int laps)
        : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * LapLengthInMeters / 1000 * MilesPerKilometer;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / _minutes) * 60;
    }

    public override double GetPace()
    {
        return _minutes / GetDistance();
    }
}
