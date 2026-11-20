
using System;

class Calculator
{
    // Textbook Problem 2.1
    public void ConvertCoordinates()
    {
        Console.Write("Enter u: ");
        double u = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter v: ");
        double v = Convert.ToDouble(Console.ReadLine());

        double x = 2 * u + 1;
        double y = 3 * v + 4;

        Console.WriteLine($"Coordinates: ({x}, {y})");
    }

    // Textbook Problem 2.10
    public void CalculatePosition()
    {
        Console.Write("Enter t in radians: ");
        double t = Convert.ToDouble(Console.ReadLine());

        double x = 1 + 2 * Math.Cos(t);
        double y = 3 + 5 * Math.Sin(t);

        Console.WriteLine($"Position: ({x:F2}, {y:F2})");
    }

    // Textbook Problem 2.15
    public void CalculateVelocity()
    {
        Console.Write("Enter time t: ");
        double t = Convert.ToDouble(Console.ReadLine());

        double x = 2 * t + 3;
        double y = 4 * Math.Pow(2 * t - 1, 2);

        double vx = 2;
        double vy = 16 * (2 * t - 1);
        double speed = Math.Sqrt(vx * vx + vy * vy);

        Console.WriteLine($"Position: ({x:F2}, {y:F2})");
        Console.WriteLine($"Velocity: ({vx:F2}, {vy:F2})");
        Console.WriteLine($"Speed: {speed:F2}");
    }
}
