public class GenderCount
{
    public void CountGender(char?[] genderCollection)
    {
        int maleCount = 0;
        int femaleCount = 0;
        int othersCount = 0;
        foreach (char? gender in genderCollection)
        {
            if (gender == 'M')
            {
                maleCount++;
            }

            else if (gender == 'F')
            {
                femaleCount++;
            }

            else
            {
                othersCount++;
            }
        }
        Console.WriteLine("Total Males:" + maleCount);
        Console.WriteLine("Total females:" + femaleCount);
        Console.WriteLine("Total Others: " + othersCount);

    }

}