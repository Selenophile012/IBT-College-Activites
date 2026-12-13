
using System;

class Exercise3
{
    public static void Run()
    {
        bool isRestaurantOpen = true;
        byte tableCount = 20;
        sbyte temperature = -5;
        short restaurantNumber = 120;
        ushort customerCount = 250;
        int orderCount = 45;
        uint customerId = 1001;
        long totalOrders = 150000;
        ulong totalCustomers = 500000;
        char restaurantGrade = 'A';
        float foodRating = 4.5f;
        double deliveryDistance = 8.75;
        decimal foodPrice = 250.50m;

        Console.WriteLine($"Boolean: {isRestaurantOpen}");
        Console.WriteLine($"Byte: {tableCount}");
        Console.WriteLine($"SByte: {temperature}");
        Console.WriteLine($"Short: {restaurantNumber}");
        Console.WriteLine($"UShort: {customerCount}");
        Console.WriteLine($"Int: {orderCount}");
        Console.WriteLine($"UInt: {customerId}");
        Console.WriteLine($"Long: {totalOrders}");
        Console.WriteLine($"ULong: {totalCustomers}");
        Console.WriteLine($"Char: {restaurantGrade}");
        Console.WriteLine($"Float: {foodRating}");
        Console.WriteLine($"Double: {deliveryDistance}");
        Console.WriteLine($"Decimal: {foodPrice}");
    }
}
