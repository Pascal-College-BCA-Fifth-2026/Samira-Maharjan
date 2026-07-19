using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

public class CounterModel : PageModel
{
    [BindProperty]
    public string Story { get; set; }

    public int CharacterCount { get; set; }

    public int WordCount { get; set; }

    public int SentenceCount { get; set; }

    public int VowelCount { get; set; }

    public int SpecialCharacterCount { get; set; }

    public bool IsCalculated { get; set; } = false;

    public void OnGet()
    {
        Story = @"Once upon a time, in a land far, far away, there lived a brave knight named Sir Lancelot.
He was known throughout the kingdom for his courage and chivalry. One day, he embarked on a quest to rescue a princess from a fearsome dragon. With his trusty sword and unwavering determination Sir Lancelot faced the dragon in an epic battle. After a fierce fight, he emerged victorious and saved the princess, earning the admiration of all who heard his tale.

The grateful king rewarded Sir Lancelot with lands and treasures beyond measure. The princess, impressed by his valor, soon fell in love with the noble knight. They were married in a grand ceremony attended by lords and ladies from across the realm. Sir Lancelot and his beloved princess lived happily ever after in a magnificent castle, where they ruled with wisdom and kindness. Their legacy became the stuff of legend, inspiring generations of knights to pursue honor, courage, and true love.";
    }

    public void OnPost()
    {
        IsCalculated = true;

        CharacterCount = Story.Length;

        WordCount = Regex.Matches(Story, @"\b\w+\b").Count;

        SentenceCount = Regex.Matches(Story, @"[.!?]").Count;

        int vowels = 0;

        foreach (char c in Story.ToLower())
        {
            if ("aeiou".Contains(c))
                vowels++;
        }

        VowelCount = vowels;

        int special = 0;

        foreach (char c in Story)
        {
            if (!char.IsLetterOrDigit(c) &&
                !char.IsWhiteSpace(c))
            {
                special++;
            }
        }

        SpecialCharacterCount = special;
    }
}