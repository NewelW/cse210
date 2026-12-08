public abstract class Event(string title, string description, string date, string time, Address address)
{
    protected string _title = title;
    protected string _description = description;
    protected string _date = date;
    protected string _time = time;
    protected Address _address = address;

    public void StandardDetails()
    {
        Console.WriteLine("Standard Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}\n\n{_description}\n\nLocation: {_address.GetDisplayString()}");
    }
    public abstract void FullDetails();
    public abstract void ShortDetails();
}
