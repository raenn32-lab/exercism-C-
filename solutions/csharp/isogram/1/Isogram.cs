using System;
using System.Collections.Generic;

public static class Isogram
{
    public static bool IsIsogram(string word)
    {
        var seenLetters = new HashSet<char>();

        foreach (char c in word)
        {
            if (!char.IsLetter(c))
            {
                continue;
            }

            char lowerChar = char.ToLowerInvariant(c);
            if (!seenLetters.Add(lowerChar))
            {
                return false;
            }
        }

        return true;
    }
}