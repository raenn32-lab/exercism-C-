using System;
using System.Collections.Generic;

public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        var proteins = new List<string>();

        for (int i = 0; i + 2 < strand.Length; i += 3)
        {
            string codon = strand.Substring(i, 3);

            if (codon is "UAA" or "UAG" or "UGA")
            {
                break;
            }

            string aminoAcid = codon switch
            {
                "AUG" => "Methionine",
                "UUU" or "UUC" => "Phenylalanine",
                "UUA" or "UUG" => "Leucine",
                "UCU" or "UCC" or "UCA" or "UCG" => "Serine",
                "UAU" or "UAC" => "Tyrosine",
                "UGU" or "UGC" => "Cysteine",
                "UGG" => "Tryptophan",
                _ => throw new ArgumentException($"Unknown codon: {codon}")
            };

            proteins.Add(aminoAcid);
        }

        return proteins.ToArray();
    }
}
