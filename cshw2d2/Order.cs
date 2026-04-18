using System;

namespace cshw2d2;

public class Order
{
    public int OrderNumber;
    public string ProductName;
    public int Quantity;
    public decimal TotalAmount;

    // Full constructor
    public Order(int orderNumber, string productName, int productQuantity, decimal orderAmount)
    {
        OrderNumber = orderNumber;
        ProductName = productName;
        Quantity = productQuantity;
        TotalAmount = orderAmount;
    }

    // Constructor (name + quantity)
    public Order(string productName, int productQuantity)
    {
        OrderNumber = 0;
        ProductName = productName;
        Quantity = productQuantity;
        TotalAmount = 0;
    }

    // Constructor (name + amount)
    public Order(string productName, decimal orderAmount)
    {
        OrderNumber = 0;
        ProductName = productName;
        Quantity = 0;
        TotalAmount = orderAmount;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"OrderNumber: {OrderNumber}, Product: {ProductName}, Quantity: {Quantity}, Total: {TotalAmount}");
    }
}
