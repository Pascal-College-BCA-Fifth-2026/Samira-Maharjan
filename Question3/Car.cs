using System;
namespace VehicleSystem
{
    // Enum inside the namespace
    public enum FuelType
    {
        Petrol,
        Diesel,
        Electric
    }

    public class Car
    {
        // Auto-implemented properties
        public string Brand { get; set; }
        public int Year { get; set; }

        // Read-only property
        public int CarAge
        {
            get
            {
                return DateTime.Now.Year - Year;
            }
        }

        public FuelType Fuel { get; set; }

        // Default constructor
        public Car()
        {
            Brand = "Unknown";
            Year = 2024;
            Fuel = FuelType.Petrol;
        }

        // Parameterized constructor
        public Car(string brand, int year, FuelType fuel)
        {
            Brand = brand;
            Year = year;
            Fuel = fuel;
        }

        // Print method
        public void PrintDetails()
        {
            Console.WriteLine("Brand : " + Brand);
            Console.WriteLine("Year  : " + Year);
            Console.WriteLine("Fuel  : " + Fuel);
            Console.WriteLine("Age   : " + CarAge + " years");
            Console.WriteLine();
        }
    }
}