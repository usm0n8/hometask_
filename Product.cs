using System;

namespace hometask;

public class Product
{
    public string? Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public Product(string Name, double Price, int Quantity)
    {
        this.Name = Name;
        this.Price = Price;
        this.Quantity = Quantity;
    }
    public void PrintProduct()
    {
        System.Console.WriteLine($"{Name}: {Price}: {Quantity} pcs");
    }
}
