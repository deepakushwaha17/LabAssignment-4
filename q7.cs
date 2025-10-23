using System;

class Program
{
    delegate string FormatText(string input);


    static string ToUpperCase(string text)
    {
        return text.ToUpper();
    }

    static string ToLowerCase(string text)
    {
        return text.ToLower();
    }

    static void Main()
    {
        string input = "Hello World";

        FormatText upperDelegate = ToUpperCase;
        FormatText lowerDelegate = ToLowerCase;

        string upperResult = upperDelegate(input);
        string lowerResult = lowerDelegate(input);

        Console.WriteLine("Original Text: " + input);
        Console.WriteLine("Uppercase: " + upperResult);
        Console.WriteLine("Lowercase: " + lowerResult);
    }
}
