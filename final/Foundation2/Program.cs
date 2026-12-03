using System;

class Program
{
    static void Main()
    {
        // Create the U.S. order.
        Address usAddress = new Address("14 Elm Lane", "Boise", "ID", "USA");
        Customer usCustomer = new Customer("Mia Reed", usAddress);
        Order usOrder = new Order(usCustomer);

        usOrder.AddProduct(new Product("Breadboard", "B101", 8.50m, 2));
        usOrder.AddProduct(new Product("Jumper wire kit", "J102", 4.00m, 1));

        // Create the Canadian order.
        Address canadaAddress = new Address("82 Cedar Lane", "Calgary", "AB", "Canada");
        Customer canadaCustomer = new Customer("Leo Park", canadaAddress);
        Order canadaOrder = new Order(canadaCustomer);

        canadaOrder.AddProduct(new Product("LED pack", "L201", 3.00m, 3));
        canadaOrder.AddProduct(new Product("Resistor kit", "R202", 6.50m, 2));

        // Print the labels and total for each order.
        Order[] orders = { usOrder, canadaOrder };

        foreach (Order order in orders)
        {
            Console.WriteLine("Packing label");
            Console.WriteLine(order.GetPackingLabel());

            Console.WriteLine("Shipping label");
            Console.WriteLine(order.GetShippingLabel());

            Console.WriteLine($"Order total: ${order.CalculateTotal():F2}");
            Console.WriteLine();
        }
    }
}