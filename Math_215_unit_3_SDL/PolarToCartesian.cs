
using System;

public class PolarToCartesian : PolarCalculation
{
    // Constructor
    public PolarToCartesian() : base("Polar to Cartesian")
    {
    }

    // Calculates Cartesian coordinates
    public override void Calculate()
    {
        Console.WriteLine($"\n{Name}");

        double r = GetValidNumber("Enter radius r: ");

        double thetaDegrees = GetValidNumber("Enter angle in degrees: ");

        double thetaRadians = DegreesToRadians(thetaDegrees);

        double x = r * Math.Cos(thetaRadians);
        double y = r * Math.Sin(thetaRadians);

        Console.WriteLine($"Cartesian coordinates: ({x:F2}, {y:F2})");
    }
}
