
using System;
using System.Globalization;

class Exercise8
{
    public static void Run()
    {
        Console.Write("Enter an ETB amount: ");

        string? input = Console.ReadLine();

        if (decimal.TryParse(
            input,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal amount) && amount > 0)
        {
            Console.WriteLine(
                $"Valid amount: {amount.ToString("N2", CultureInfo.InvariantCulture)} ETB");
        }
        else
        {
            Console.WriteLine("Invalid amount. Enter a positive number.");
        }
    }
}
