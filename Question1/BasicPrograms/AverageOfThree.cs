public class AverageOfThree
{
    public void CalculateAverage(decimal a, decimal b, decimal c)
    {
        decimal average = (a + b + c) / 3;
        Console.WriteLine($"The average of {a}, {b}, and {c} is: {average:F5}");

    }
}