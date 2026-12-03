using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Video circuits = new Video("Lighting an LED", "Circuit Bench", 180);
        circuits.AddComment(new Comment("Mia", "I could see the flat side of the LED."));
        circuits.AddComment(new Comment("Luis", "Which resistor did you use?"));
        circuits.AddComment(new Comment("Ava", "My green LED lit up too."));

        Video logic = new Video("Building a Truth Table", "Digital Lab", 245);
        logic.AddComment(new Comment("Noah", "The last row helped me understand AND."));
        logic.AddComment(new Comment("Iris", "Can you try XOR next?"));
        logic.AddComment(new Comment("Leo", "I drew the table along with you."));

        Video meter = new Video("Reading a Multimeter", "Bench Notes", 210);
        meter.AddComment(new Comment("Sam", "Now I see where the black lead goes."));
        meter.AddComment(new Comment("Ana", "My battery read 1.48 volts."));
        meter.AddComment(new Comment("Kai", "The close-up of the dial helped."));

        List<Video> videos = new List<Video> { circuits, logic, meter };

        foreach (Video video in videos)
        {
            Console.WriteLine(video.GetDisplayText());
            Console.WriteLine();
        }
    }
}