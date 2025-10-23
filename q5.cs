using System;

class Car
{
    private int speed;

    public int Speed
    {
        get { return speed; }
        set
        {
            if (value > 180)
            {
                Console.WriteLine($"Speed {value} km/h exceeds the limit. Resetting to 180 km/h.");
                speed = 180;
            }
            else
            {
                speed = value;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Car car = new Car();

        car.Speed = 150;
        Console.WriteLine("Speed set to 150 → Current Speed: " + car.Speed + " km/h");

        car.Speed = 200;
        Console.WriteLine("Speed set to 200 → Current Speed: " + car.Speed + " km/h");
    }
}
