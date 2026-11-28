using System;
using System.Collections.Generic;

public static class BottleSong
{
    private static readonly string[] NumberWords =
    {
        "no", "one", "two", "three", "four",
        "five", "six", "seven", "eight", "nine", "ten"
    };

    public static IEnumerable<string> Recite(int startBottles, int takeDown)
    {
        var result = new List<string>();

        for (int i = 0; i < takeDown; i++)
        {
            int current = startBottles - i;
            int next = current - 1;

            string currentWord = NumberWords[current];
            string capitalCurrentWord = char.ToUpper(currentWord[0]) + currentWord[1..];
            string currentBottle = current == 1 ? "bottle" : "bottles";

            string nextWord = NumberWords[next];
            string nextBottle = next == 1 ? "bottle" : "bottles";

            result.Add($"{capitalCurrentWord} green {currentBottle} hanging on the wall,");
            result.Add($"{capitalCurrentWord} green {currentBottle} hanging on the wall,");
            result.Add("And if one green bottle should accidentally fall,");
            result.Add($"There'll be {nextWord} green {nextBottle} hanging on the wall.");

            if (i < takeDown - 1)
            {
                result.Add(string.Empty);
            }
        }

        return result;
    }
}