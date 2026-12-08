public class SwimmingActivity(string date, int length, int laps) : Activity(date, length)
{
    private int _laps = laps;

    public override void GetSummary()
    {
        Console.WriteLine($"{_date} Swimming ({_length} min): Distance: {GetDistance()} km, Speed {GetSpeed()} kph, Pace: {GetPace()} min per km");
    }

    protected override double GetDistance()
    {
        return _laps * 50 / 1000;
    }

    protected override double GetPace()
    {
        return _length / GetDistance();
    }

    protected override double GetSpeed()
    {
        return 60 / GetPace();
    }
}
