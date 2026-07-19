class Program
{
    static void Main()
    {
        // Employee emp = new Employee("John");
        // Not allowed because Employee is abstract.

        FullTimeEmployee emp1 = new FullTimeEmployee("Alisha");
        emp1.Work();

        Manager manager = new Manager("Ishan");
        manager.Work();
    }
}