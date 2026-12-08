public class CyclingActivity(string date, int length, double speed) : Activity(date, length)
{
    private double _speed = speed;

    public override void GetSummary()
    {
        Console.WriteLine($"{_date} Cycling ({_length} min): Distance: {GetDistance()} km, Speed {GetSpeed()} kph, Pace: {GetPace()} min per km");
    }

    protected override double GetDistance()
    {
        return _speed * _length;
    }

    protected override double GetPace()
    {
        return 60 / GetSpeed();
    }

    protected override double GetSpeed()
    {
        return _speed;
    }
}
