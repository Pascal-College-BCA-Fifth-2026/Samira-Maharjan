using System;
// Abstract class cannot be instantiated
abstract class Employee
{
    public string Name;
    public Employee(string name)
    {
        Name = name;
    }

    // Method to be overridden
    public abstract void Work();
}

class FullTimeEmployee : Employee
{
    public FullTimeEmployee(string name) : base(name)
    {
    }

    public override void Work()
    {
        Console.WriteLine(Name + " is working full-time.");
    }
}

// Grandchild class
sealed class Manager : FullTimeEmployee
{
    public Manager(string name) : base(name)
    {
    }

    public override void Work()
    {
        Console.WriteLine(Name + " is managing the company.");
    }
}