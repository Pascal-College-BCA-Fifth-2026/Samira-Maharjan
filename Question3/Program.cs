using System;
using VehicleSystem;
class Program
{
    static void Main(string[] args)
    {
        // Object using default constructor
        Car car1 = new Car();

        // Object using parameterized constructor
        Car car2 = new Car("Toyota", 2021, FuelType.Petrol);

        Console.WriteLine("Car 1 Details");
        car1.PrintDetails();

        Console.WriteLine("Car 2 Details");
        car2.PrintDetails();

        Console.ReadLine();
    }
}