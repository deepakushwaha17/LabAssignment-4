using System;

class Employee
{
    private double basicSalary;

    public Employee(double salary)
    {
        basicSalary = salary;
    }

    public double TotalSalary
    {
        get
        {
            return basicSalary + (0.20 * basicSalary);
        }
    }
}

class Program
{
    static void Main()
    {
        Employee emp = new Employee(30000);

        Console.WriteLine("Basic Salary: 30000");
        Console.WriteLine("Total Salary (with 20% bonus): " + emp.TotalSalary);
    }
}
