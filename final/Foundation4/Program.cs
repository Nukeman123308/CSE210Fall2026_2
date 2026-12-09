using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Create one activity of each type.
        Running running = new Running(
            "08 Dec 2026", 30, 3.0);

        Cycling cycling = new Cycling(
            "08 Dec 2026", 45, 12.0);

        Swimming swimming = new Swimming(
            "08 Dec 2026", 40, 30);

        // Store all activities in the same list.
        List<Activity> activities = new List<Activity>
        {
            running,
            cycling,
            swimming
        };

        Console.WriteLine("========================================");
        Console.WriteLine("          EXERCISE TRACKER");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Display the summary of each activity.
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
            Console.WriteLine();
        }
    }
}