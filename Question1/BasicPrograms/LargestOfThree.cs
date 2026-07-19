using System;
public class LargestOfThree
{
    public void FindLargest()
    {

        Console.Write("Enter the first number:");
        float a = float.Parse(Console.ReadLine());
        Console.Write("Enter the second number:");
        float b = float.Parse(Console.ReadLine());
        Console.Write("Enter the third number:");
        float c = float.Parse(Console.ReadLine());
        if (a > b && a > c)
        {
            Console.WriteLine("The largest number is " + a);
        }
        else if (b > c && b > a)
        {
            Console.WriteLine("The largest number is " + b);

        }
        else
        {
            Console.WriteLine("The largest number is " + c);
        }
    }

}
