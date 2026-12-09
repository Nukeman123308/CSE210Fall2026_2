using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Create addresses for the three events.
        Address lectureAddress = new Address(
            "120 College Avenue", "Rexburg", "ID", "USA");

        Address receptionAddress = new Address(
            "45 Main Street", "Idaho Falls", "ID", "USA");

        Address outdoorAddress = new Address(
            "200 Park Avenue", "Rexburg", "ID", "USA");

        // Create a lecture.
        Lecture lecture = new Lecture(
            "Introduction to Electrical Engineering",
            "Learn about circuits and electronic components.",
            "January 15, 2027",
            "2:00 PM",
            lectureAddress,
            "Daniel Smith",
            100);

        // Create a reception.
        Reception reception = new Reception(
            "Engineering Student Reception",
            "Meet other engineering students and faculty members.",
            "January 20, 2027",
            "6:00 PM",
            receptionAddress,
            "events@example.com");

        // Create an outdoor gathering.
        OutdoorGathering gathering = new OutdoorGathering(
            "Community Summer Picnic",
            "Enjoy outdoor games, food, and time with friends.",
            "June 12, 2027",
            "12:00 PM",
            outdoorAddress,
            "Sunny with a temperature of 75 degrees Fahrenheit");

        // Store all three events in a list.
        List<Event> events = new List<Event>
        {
            lecture,
            reception,
            gathering
        };

        // Display all three marketing messages for each event.
        foreach (Event currentEvent in events)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(currentEvent.GetEventType().ToUpper());
            Console.WriteLine("========================================");

            Console.WriteLine("\nSTANDARD DETAILS");
            Console.WriteLine(currentEvent.GetStandardDetails());

            Console.WriteLine("\nFULL DETAILS");
            Console.WriteLine(currentEvent.GetFullDetails());

            Console.WriteLine("\nSHORT DESCRIPTION");
            Console.WriteLine(currentEvent.GetShortDescription());

            Console.WriteLine();
        }
    }
}