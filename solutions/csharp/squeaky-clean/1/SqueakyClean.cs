using System;
using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder();
        bool isAfterDash = false;

        foreach (char c in identifier)
        {
            if (c == ' ')
            {
                sb.Append('_');
            }
            else if (char.IsControl(c))
            {
                sb.Append("CTRL");
            }
            else if (c == '-')
            {
                isAfterDash = true;
                continue;
            }
            else if (char.IsLetter(c) && (c < 'α' || c > 'ω'))
            {
                sb.Append(isAfterDash ? char.ToUpperInvariant(c) : c);
            }

            isAfterDash = false;
        }

        return sb.ToString();
    }
}