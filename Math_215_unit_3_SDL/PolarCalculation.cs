
using System;

public abstract class PolarCalculation
{
    // Stores the name of the calculation
    public string Name { get; }

    // Constructor
    public PolarCalculation(string name)
    {
        Name = name;
    }

    // Every child class must have its own Calculate method
    public abstract void Calculate();

    // Gets a valid number from the user
    protected double GetValidNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string? input = Console.ReadLine();

            if (double.TryParse(input, out double number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }

    // Converts degrees into radians
    protected double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180;
    }
}
