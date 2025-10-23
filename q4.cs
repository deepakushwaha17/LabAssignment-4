using System;

class Product
{
    public double Price { get; set; }
    public double Discount { get; set; }

    public double CalculateFinalPrice()
    {
        return Price - (Price * Discount / 100);
    }
}

class Program
{
    static void Main()
    {
        Product p = new Product();

        p.Price = 2000;
        p.Discount = 10;

        double finalPrice = p.CalculateFinalPrice();

        Console.WriteLine("Product Price: " + p.Price);
        Console.WriteLine("Discount: " + p.Discount + "%");
        Console.WriteLine("Final Price after discount: " + finalPrice);
    }
}
