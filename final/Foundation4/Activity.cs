public abstract class Activity(string date, int length)
{
    protected string _date = date;
    protected int _length = length;


    public abstract void GetSummary();
    protected abstract double GetDistance();
    protected abstract double GetSpeed();
    protected abstract double GetPace();
}
