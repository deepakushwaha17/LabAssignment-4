using System;

class Program
{
    delegate void BillingOperation(double amount);

    static void ShowTotal(double amount)
    {
        Console.WriteLine($"Original Price: ₹{amount:0.00}");
    }

    static void ApplyDiscount(double amount)
    {
        double discounted = amount * (1 - 0.10);
        Console.WriteLine($"After 10% Discount: ₹{discounted:0.00}");
    }

    static void AddTax(double amount)
    {
        double discounted = amount * 0.90;
        double tax = discounted * 0.18;
        Console.WriteLine($"GST (18%) on discounted price: ₹{tax:0.00} => Price with tax: ₹{(discounted + tax):0.00}");
    }

    static void FinalBill(double amount)
    {
        double discounted = amount * 0.90;
        double tax = discounted * 0.18;
        double finalAmount = discounted + tax;
        Console.WriteLine($"Final Payable Amount: ₹{finalAmount:0.00}");
    }

    static void Main()
    {
        BillingOperation ops = ShowTotal;
        ops += ApplyDiscount;
        ops += AddTax;
        ops += FinalBill;

        double price = 5000.0;
        Console.WriteLine("Processing billing steps for item worth ₹5000:\n");
        ops(price);
    }
}
