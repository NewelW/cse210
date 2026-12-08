using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Currently Planned Events:");

        List<Event> events = [];
        Address receptionAddress = new Address("2410 S 312th St", "Federal Way", "WA 98003", "USA");
        ReceptionEvent receptionEvent = new ReceptionEvent("Jack and Jane's Wedding Reception",
        "This is a party for Jack and Jane for their reception.",
        "1969, 12, 31",
        "5:00 PM",
        receptionAddress,
        "reception.rsvp@example.com");
        events.Add(receptionEvent);

        Address outdoorAddress = new Address("10201 NE 4th St", "Bellevue", "WA 98004", "USA");
        OutdoorEvent outdoorEvent = new OutdoorEvent("Party with the Aliens",
        "The aliens are coming on this date to visit us!",
        "2345, 4, 2",
        "2:36 PM",
        outdoorAddress,
        "Slightly cloudy with a chance of snow!");
        events.Add(outdoorEvent);

        Address lectureAddress = new Address("3000 Landerholm Cir SE", "Bellevue", "WA 98005", "USA");
        LectureEvent lectureEvent = new LectureEvent("George Bush's reunion",
        "This is totally not made up and he will actually be here!",
        "2011, 3, 13",
        "6:00 AM",
        lectureAddress,
        "George Bush", 450);
        events.Add(lectureEvent);

        foreach (Event specifiedEvent in events)
        {
            Console.WriteLine("\n");
            Console.WriteLine("---------------------");
            specifiedEvent.StandardDetails();
            Console.WriteLine("---------------------");
            specifiedEvent.FullDetails();
            Console.WriteLine("---------------------");
            specifiedEvent.ShortDetails();
            Console.WriteLine("---------------------");
        }
    }
}