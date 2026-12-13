
using System;

class Exercise5
{
    public static void Run()
    {
        int integerResult = 7 / 2;
        decimal decimalResult = (decimal)7 / 2;

        Console.WriteLine($"Integer division: {integerResult}");
        Console.WriteLine($"Decimal division: {decimalResult}");

        // Decimal division is better for splitting delivery fees.
    }
}
