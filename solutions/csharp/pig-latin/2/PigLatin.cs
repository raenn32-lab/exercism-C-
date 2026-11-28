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
        if (Regex.IsMatch(word, @"^([aeiou]|xr|yt)"))
        {
            return word + "ay";
        }

        var quMatch = Regex.Match(word, @"^([^aeiou]*qu)(.+)");
        if (quMatch.Success)
        {
            return quMatch.Groups[2].Value + quMatch.Groups[1].Value + "ay";
        }

        var yMatch = Regex.Match(word, @"^([^aeiou]+)(y.*)");
        if (yMatch.Success)
        {
            return yMatch.Groups[2].Value + yMatch.Groups[1].Value + "ay";
        }

        var consonantMatch = Regex.Match(word, @"^([^aeiou]+)(.+)");
        if (consonantMatch.Success)
        {
            return consonantMatch.Groups[2].Value + consonantMatch.Groups[1].Value + "ay";
        }

        return word + "ay";
    }
}
