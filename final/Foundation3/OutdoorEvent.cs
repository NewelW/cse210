public class OutdoorEvent(string title, string description, string date, string time, Address address, string weatherForcast) : Event(title, description, date, time, address)
{
    private string _weatherForcast = weatherForcast; 

    public override void FullDetails()
    {
        Console.WriteLine("Full Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}\nCurrent Forcast: {_weatherForcast}\n\n{_description}\n\nLocation: {_address.GetDisplayString()}");
    }

    public override void ShortDetails()
    {
        Console.WriteLine("Short Outdoor Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}");
    }
}
