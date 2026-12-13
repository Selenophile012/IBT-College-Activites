
using System.Globalization;

var topUps = new List<TopUp>();

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"\nTop-up {i}");

    Console.Write("Customer name: ");
    string name = Console.ReadLine() ?? "";

    while (string.IsNullOrWhiteSpace(name))
    {
        Console.Write("Please enter a valid name: ");
        name = Console.ReadLine() ?? "";
    }

    Console.Write("Network (Ethio Telecom or Safaricom): ");
    string network = Console.ReadLine() ?? "";

    decimal amount;

    while (true)
    {
        Console.Write("Amount in ETB: ");
        string input = Console.ReadLine() ?? "";

        if (decimal.TryParse(input, NumberStyles.Number,
            CultureInfo.CurrentCulture, out amount)
            && amount > 0 && amount <= 5000)
        {
            break;
        }

        Console.WriteLine("Invalid amount. Enter a number greater than 0 and not more than 5000.");
    }

    decimal bonusRate = network.Trim().ToLowerInvariant() switch
    {
        "ethio telecom" => 0.05m,
        "safaricom" => 0.03m,
        _ => 0m
    };

    decimal bonus = amount * bonusRate;
    decimal extra = amount >= 1000 ? 20m : 0m;
    decimal total = amount + bonus + extra;

    topUps.Add(new TopUp(name, network, amount, bonus, extra, total));
}

Console.WriteLine("\n========== TOP-UP RECEIPTS ==========");
Console.WriteLine(
    $"{"Customer",-18} {"Network",-16} {"Amount",12} {"Bonus",10} {"Extra",10} {"Total",12}");

decimal grandTotal = 0;

foreach (var topUp in topUps)
{
    Console.WriteLine(
        $"{topUp.Name,-18} {topUp.Network,-16} " +
        $"{topUp.Amount,12:N2} {topUp.Bonus,10:N2} " +
        $"{topUp.Extra,10:N2} {topUp.Total,12:N2}");

    grandTotal += topUp.Total;
}

Console.WriteLine("-----------------------------------------------");
Console.WriteLine($"{"GRAND TOTAL:",-56}{grandTotal:N2} ETB");

record TopUp(
    string Name,
    string Network,
    decimal Amount,
    decimal Bonus,
    decimal Extra,
    decimal Total
);

