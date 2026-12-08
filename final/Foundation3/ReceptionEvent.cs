public class ReceptionEvent(string title, string description, string date, string time, Address address, string rsvpEmail) : Event(title, description, date, time, address)
{
    private string _rsvpEmail = rsvpEmail;

    public override void FullDetails()
    {
        Console.WriteLine("Full Reception Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}\nRSVP: {_rsvpEmail}\n\n{_description}\n\nLocation: {_address.GetDisplayString()}");
    }

    public override void ShortDetails()
    {
        Console.WriteLine("Short Reception Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}");
    }
}
