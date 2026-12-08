public class LectureEvent(string title, string description, string date, string time, Address address, string speaker, int capacity) : Event(title, description, date, time, address)
{
    private string _speaker = speaker; 
    private int _capacity = capacity; 

    public override void FullDetails()
    {
        Console.WriteLine("Full Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}\nSpeaking: {_speaker}\nCapacity: {_capacity}\n\n{_description}\n\nLocation: {_address.GetDisplayString()}");
    }

    public override void ShortDetails()
    {
        Console.WriteLine("Short Lecture Details\n");
        Console.WriteLine($"{_title} : {_date} @ {_time}");
    }
}
