using System;
using System.Collections.Generic;
using System.Linq;

public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        var uniqueMultiples = new HashSet<int>();

        foreach (int baseValue in multiples)
        {
            if (baseValue <= 0)
            {
                continue;
            }

            for (int current = baseValue; current < max; current += baseValue)
            {
                uniqueMultiples.Add(current);
            }
        }

        return uniqueMultiples.Sum();
    }
}