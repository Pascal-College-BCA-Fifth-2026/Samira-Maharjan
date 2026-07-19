public class AverageCalculation
{
    public decimal CalculateAverage(params decimal[] numbers)
    {
        decimal sum = 0;

        foreach (decimal number in numbers)
        {
            sum += number;
        }

        return sum / numbers.Length;
    }
}

