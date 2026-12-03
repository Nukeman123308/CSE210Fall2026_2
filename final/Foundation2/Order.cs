using System;
using System.Collections.Generic;

public class Order
{
    private Customer _customer;
    private List<Product> _products = new List<Product>();

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal CalculateTotal()
    {
        decimal total = 0m;

        foreach (Product product in _products)
        {
            total += product.GetTotalPrice();
        }

        if (_customer.LivesInUSA())
        {
            return total + 5m;
        }

        return total + 35m;
    }

    public string GetPackingLabel()
    {
        List<string> lines = new List<string>();

        foreach (Product product in _products)
        {
            lines.Add(product.GetPackingLine());
        }

        return string.Join(Environment.NewLine, lines);
    }

    public string GetShippingLabel()
    {
        return _customer.GetShippingNameAndAddress();
    }
}