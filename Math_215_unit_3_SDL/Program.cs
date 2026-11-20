
using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            // Display the main menu
            Console.WriteLine(); 
            Console.WriteLine("\n================================");
            Console.WriteLine("       POLAR CALCULATOR");
            Console.WriteLine("================================");

            Console.WriteLine("1. Cartesian to Polar");
            Console.WriteLine("2. Polar to Cartesian");
            Console.WriteLine("3. Polar Curve");
            Console.WriteLine("4. Exit");

            Console.Write("\nSelect an option: ");

            // Get the user's selection
            string input = Console.ReadLine() ?? "";
            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            // Create the selected calculator
            PolarCalculation? calculation = null;

            switch (choice)
            {
                case 1:
                    calculation = new CartesianToPolar();
                    break;

                case 2:
                    calculation = new PolarToCartesian();
                    break;

                case 3:
                    calculation = new PolarCurve();
                    break;

                case 4:
                    running = false;
                    Console.WriteLine("Thank you for using Polar Calculator!");
                    break;

                default:
                    Console.WriteLine("Invalid selection. Please choose 1-4.");
                    break;
            }

            // Run the selected calculation
            if (calculation != null)
            {
                calculation.Calculate();
            }
        }
    }
}
