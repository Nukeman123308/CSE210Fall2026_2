
using System;

class Program
{
    static void Main()
    {
        Calculator calculator = new Calculator();
        Console.WriteLine();
        Console.WriteLine("MATH 215 - Unit 2 Calculator");
        Console.WriteLine("1. Coordinate Conversion");
        Console.WriteLine("2. Parametric Position");
        Console.WriteLine("3. Velocity and Speed");

        Console.Write("\nChoose a problem (1-3): ");
        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            calculator.ConvertCoordinates();
        }
        else if (choice == "2")
        {
            calculator.CalculatePosition();
        }
        else if (choice == "3")
        {
            calculator.CalculateVelocity();
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}
