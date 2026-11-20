
using System;

public class PolarCurve : PolarCalculation
{
    // Constructor
    public PolarCurve() : base("Polar Curve")
    {
    }

    // Calculates points on different polar curves
    public override void Calculate()
    {
        Console.WriteLine("\n--- Polar Curve Calculator ---");
        Console.WriteLine("1. r = sin(theta)");
        Console.WriteLine("2. r = 2 + 2cos(theta)");
        Console.WriteLine("3. r = 2sin(3theta)"); 

        // Ask the user to select an equation
        double choice;

        do
        {
            choice = GetValidNumber("Select an equation (1-3): ");

            if (choice != 1 && choice != 2 && choice != 3)
            {
                Console.WriteLine("Please enter 1, 2, or 3.");
            }

        } while (choice != 1 && choice != 2 && choice != 3);

        // Get the angle range from the user
        double startAngle = GetValidNumber("Enter starting angle in degrees: ");
        double endAngle = GetValidNumber("Enter ending angle in degrees: ");
        double step = GetValidNumber("Enter angle increment in degrees: ");

        // Make sure the inputs are valid
        while (step <= 0 || startAngle > endAngle)
        {
            Console.WriteLine("The increment must be positive, and the starting angle must not exceed the ending angle.");

            startAngle = GetValidNumber("Enter starting angle in degrees: ");
            endAngle = GetValidNumber("Enter ending angle in degrees: ");
            step = GetValidNumber("Enter angle increment in degrees: ");
        }

        Console.WriteLine("\nTheta (degrees)\tRadius (r)");
        Console.WriteLine("-----------------------------");

        // Calculate the radius at each angle
        for (double angle = startAngle; angle <= endAngle; angle += step)
        {
            // Convert degrees to radians
            double radians = DegreesToRadians(angle);

            double radius = 0;

            // Calculate the selected polar equation
            switch ((int)choice)
            {
                case 1:
                    radius = Math.Sin(radians);
                    break;

                case 2:
                    radius = 2 + 2 * Math.Cos(radians);
                    break;

                case 3:
                    radius = 2 * Math.Sin(3 * radians);
                    break;
            }

            Console.WriteLine($"{angle:F2}\t\t{radius:F4}");
        }
    }
}
