using System;

public static class ResistorColorDuo
{
    private static readonly string[] ColorList =
    {
        "black", "brown", "red", "orange", "yellow",
        "green", "blue", "violet", "grey", "white"
    };

    public static int Value(string[] colors)
    {
        int firstDigit = Array.IndexOf(ColorList, colors[0]);
        int secondDigit = Array.IndexOf(ColorList, colors[1]);

        return firstDigit * 10 + secondDigit;
    }
}