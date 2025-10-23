using System;

class Student
{
    private int age;
    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 5 && value <= 25)
            {
                age = value;
            }
            else
            {
                Console.WriteLine($"Invalid age: {value}. Setting default age to 18.");
                age = 18;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Student s1 = new Student();

        s1.Age = 4;
        Console.WriteLine("Age set to 4 → Actual Age: " + s1.Age);

        s1.Age = 20;
        Console.WriteLine("Age set to 20 → Actual Age: " + s1.Age);

        s1.Age = 30;
        Console.WriteLine("Age set to 30 → Actual Age: " + s1.Age);
    }
}
