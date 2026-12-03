using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class PigLatin
{
    public static string Translate(string word)
    {
        return string.Join(" ", word.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(TranslateWord));
    }

    private static string TranslateWord(string word)
    {
        // Правило 1: починається з голосної або з "xr" чи "yt"
        if (Regex.IsMatch(word, @"^([aeiou]|xr|yt)"))
        {
            return word + "ay";
        }

        // Правило 3: початкові приголосні (можливо 0+) разом із "qu"
        var quMatch = Regex.Match(word, @"^([^aeiou]*qu)(.+)");
        if (quMatch.Success)
        {
            return quMatch.Groups[2].Value + quMatch.Groups[1].Value + "ay";
        }

        // Правило 4: "y" після одного або кількох приголосних (наприклад, "my", "rhythm")
        var yMatch = Regex.Match(word, @"^([^aeiou]+)(y.*)");
        if (yMatch.Success)
        {
            return yMatch.Groups[2].Value + yMatch.Groups[1].Value + "ay";
        }

        // Правило 2: починається з однієї або кількох приголосних
        var consonantMatch = Regex.Match(word, @"^([^aeiou]+)(.+)");
        if (consonantMatch.Success)
        {
            return consonantMatch.Groups[2].Value + consonantMatch.Groups[1].Value + "ay";
        }

        return word + "ay";
    }
}
