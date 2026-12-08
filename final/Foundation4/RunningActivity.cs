public class RunningActivity(string date, int length, double distance) : Activity(date, length)
{
    private double _distance = distance;

    public override void GetSummary()
    {
        Console.WriteLine($"{_date} Running ({_length} min): Distance: {GetDistance()} km, Speed {GetSpeed()} kph, Pace: {Math.Round(GetPace(), 2)} min per km");
    }

    protected override double GetDistance()
    {
        return _distance;
    }

    protected override double GetPace()
    {
        return _length / _distance;
    }

    protected override double GetSpeed()
    {
        return 60 / GetPace();
    }
}
