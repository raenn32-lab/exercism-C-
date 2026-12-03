using System;
using System.Collections.Generic;

public static class Pangram
{
    public static bool IsPangram(string input)
    {
        var letters = new HashSet<char>();

        foreach (char c in input.ToLowerInvariant())
        {
            if (c >= 'a' && c <= 'z')
            {
                letters.Add(c);
            }
        }

        return letters.Count == 26;
    }
}