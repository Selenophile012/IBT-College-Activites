
using System;

class Exercise7
{
    public static void Run()
    {
        string? restaurantName = null;

        int length1 = restaurantName != null
            ? restaurantName.Length
            : 0;

        int length2 = restaurantName?.Length ?? 0;

        int? length3 = restaurantName?.Length;

        Console.WriteLine($"Explicit null check: {length1}");
        Console.WriteLine($"Null coalescing: {length2}");
        Console.WriteLine($"Null conditional: {length3}");
    }
}
