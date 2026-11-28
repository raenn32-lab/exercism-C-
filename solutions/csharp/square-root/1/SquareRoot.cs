using System;

public static class SquareRoot
{
    public static int Root(int number)
    {
        if (number <= 1)
        {
            return number;
        }

        long left = 1;
        long right = number;

        while (left <= right)
        {
            long mid = left + (right - left) / 2;
            long square = mid * mid;

            if (square == number)
            {
                return (int)mid;
            }
            if (square < number)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return (int)right;
    }
}