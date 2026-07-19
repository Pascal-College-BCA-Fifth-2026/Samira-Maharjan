using System;
public class VowelCheck
{
    public void VowelChecker()
    {
        Console.Write("Enter an alphabet:");
        char ch = char.Parse(Console.ReadLine());
        if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u' || ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U')
        {
            Console.WriteLine(ch + " is a vowel.");
        }
        else
        {
            Console.WriteLine(ch + " is a consonant.");
        }

    }
}