
using System;
using System.Collections.Generic;

class Exercise6
{
    public static void Run()
    {
        int firstNumber = 100;
        int secondNumber = firstNumber;

        secondNumber = 200;

        List<string> firstList = new List<string>
        {
            "Pizza",
            "Burger"
        };

        List<string> secondList = firstList;

        secondList.Add("Pasta");

        Console.WriteLine($"First integer: {firstNumber}");
        Console.WriteLine($"Second integer: {secondNumber}");

        Console.WriteLine("First list:");
        foreach (string item in firstList)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Second list:");
        foreach (string item in secondList)
        {
            Console.WriteLine(item);
        }
    }
}
