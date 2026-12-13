
using System;

class Exercise4
{
    public static void Run()
    {
        decimal subtotal = 1480.50m;
        decimal deliveryFee = 60m;
        decimal total = subtotal + deliveryFee;

        Console.WriteLine($"{"Subtotal:",-15}{subtotal,10:N2}");
        Console.WriteLine($"{"Delivery fee:",-15}{deliveryFee,10:N2}");
        Console.WriteLine($"{"Total:",-15}{total,10:N2}");
    }
}
