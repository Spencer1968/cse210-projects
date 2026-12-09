using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("525 S Center St", "Rexburg", "ID", "USA");
        Lecture lecture = new Lecture(
            "Intro to Object-Oriented Design",
            "A practical look at inheritance, encapsulation, and clean class boundaries.",
            "2026-10-14",
            "2:00 PM",
            lectureAddress,
            "Dr. Samuel Vance",
            120
        );

        Address receptionAddress = new Address("450 W 4th S", "Rexburg", "ID", "USA");
        Reception reception = new Reception(
            "Autumn Networking Social",
            "Evening refreshments and casual conversation for students and local guests.",
            "2026-11-05",
            "6:30 PM",
            receptionAddress,
            "rsvp@eventplanner.example.com"
        );

        Address outdoorAddress = new Address("100 N 2nd W", "Rexburg", "ID", "USA");
        OutdoorGathering outdoor = new OutdoorGathering(
            "Community Park Picnic",
            "Lawn games, snacks, and an afternoon meetup at the park.",
            "2026-09-19",
            "1:00 PM",
            outdoorAddress,
            "Sunny and mild, around 68°F with a light breeze"
        );

        List<Event> events = new List<Event> { lecture, reception, outdoor };

        foreach (Event ev in events)
        {
            Console.WriteLine("--- Standard Details ---");
            Console.WriteLine(ev.GetStandardDetails());
            Console.WriteLine();

            Console.WriteLine("--- Full Details ---");
            Console.WriteLine(ev.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("--- Short Description ---");
            Console.WriteLine(ev.GetShortDescription());
            Console.WriteLine("\n=============================================\n");
        }
    }
}