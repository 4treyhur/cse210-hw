using System;
using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    protected int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // Distance in miles.
    public abstract double GetDistance();

    // Speed in miles per hour.
    public abstract double GetSpeed();

    // Pace in minutes per mile.
    public abstract double GetPace();

    public string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        string activityName = GetType().Name;
        string distance = GetDistance().ToString("F1", CultureInfo.InvariantCulture);
        string speed = GetSpeed().ToString("F1", CultureInfo.InvariantCulture);
        string pace = GetPace().ToString("F1", CultureInfo.InvariantCulture);

        return $"{date} {activityName} ({_minutes} min) - Distance {distance} miles, Speed {speed} mph, Pace: {pace} min per mile";
    }
}
