
using System;

public class CartesianToPolar : PolarCalculation
{
    // Constructor
    public CartesianToPolar() : base("Cartesian to Polar")
    {
    }

    // Calculates polar coordinates
    public override void Calculate()
    {
        Console.WriteLine($"\n{Name}");

        double x = GetValidNumber("Enter x coordinate: ");
        double y = GetValidNumber("Enter y coordinate: ");

        double r = Math.Sqrt(x * x + y * y);

        if (x == 0 && y == 0)
        {
            Console.WriteLine("Radius: 0");
            Console.WriteLine("The angle is undefined at the origin.");
            return;
        }

        double thetaRadians = Math.Atan2(y, x);

        double thetaDegrees = thetaRadians * 180 / Math.PI;

        if (thetaDegrees < 0)
        {
            thetaDegrees += 360;
        }

        Console.WriteLine($"Radius: {r:F2}");
        Console.WriteLine($"Angle: {thetaDegrees:F2} degrees");
    }
}
