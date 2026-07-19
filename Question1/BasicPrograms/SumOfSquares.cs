public class SumOfSquares
{
    public void CalculateSumofSquares()
    {
        Console.Write("Enter a natural number:");
        int num = int.Parse(Console.ReadLine());
         int sum = 0;

            for (int i = 1; i <= num; i++)
            {
                sum += i * i; 
            }

            Console.WriteLine($"Sum of Squares of the number {num} = " + sum);
    }

}