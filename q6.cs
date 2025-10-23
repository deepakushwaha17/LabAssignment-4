using System;

class Program
{
    delegate int Operation(int a, int b);

    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }

    static void Main()
    {
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Operation addOperation = Add;
        Operation subOperation = Subtract;

        int sum = addOperation(num1, num2);
        int difference = subOperation(num1, num2);

        Console.WriteLine("\nResults using delegates:");
        Console.WriteLine($"Addition: {num1} + {num2} = {sum}");
        Console.WriteLine($"Subtraction: {num1} - {num2} = {difference}");
    }
}
