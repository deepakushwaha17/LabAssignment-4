using System;

class Program
{
    delegate void ConvertTemperature(double celsius);

    static void CelsiusToFahrenheit(double celsius)
    {
        double fahrenheit = (celsius * 9 / 5) + 32;
        Console.WriteLine($"{celsius}°C = {fahrenheit:0.00}°F");
    }

    static void CelsiusToKelvin(double celsius)
    {
        double kelvin = celsius + 273.15;
        Console.WriteLine($"{celsius}°C = {kelvin:0.00} K");
    }

    static void Main()
    {
        double temperature = 25;

        ConvertTemperature toF = CelsiusToFahrenheit;
        ConvertTemperature toK = CelsiusToKelvin;

        Console.WriteLine("Temperature Conversions for 25°C:\n");
        toF(temperature);
        toK(temperature);
    }
}
