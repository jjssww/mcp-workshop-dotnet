using System;

namespace MyMonkeyApp;

internal class Program
{
    private static readonly string[] AsciiArts = new[]
    {
        @"  (o.o)   ",
        @" (:'')>   ",
        @"  ("""")   ",
        @"  (o_0)   ",
        @"  ('.')   ",
        @"  ( ^.^)  ",
        @"  (='.'=) ",
        @"  (._.)   ",
        @"  (o.o)/  ",
        @"  (¬_¬)   "
    };

    private static void Main()
    {
        var exit = false;
        var rand = new Random();
        while (!exit)
        {
            Console.Clear();
            // 랜덤 ASCII 아트 출력
            Console.WriteLine(AsciiArts[rand.Next(AsciiArts.Length)]);
            Console.WriteLine("============================");
            Console.WriteLine("🐒 Monkey App Menu 🐒");
            Console.WriteLine("============================");
            Console.WriteLine("1. List all monkeys");
            Console.WriteLine("2. Get details for a specific monkey by name");
            Console.WriteLine("3. Get a random monkey");
            Console.WriteLine("4. Exit app");
            Console.Write("Select an option (1-4): ");
            var input = Console.ReadLine();
            Console.WriteLine();
            switch (input)
            {
                case "1":
                    ListAllMonkeys();
                    break;
                case "2":
                    GetMonkeyByName();
                    break;
                case "3":
                    GetRandomMonkey();
                    break;
                case "4":
                    exit = true;
                    Console.WriteLine("Goodbye! 🐵");
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
            if (!exit)
            {
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }

    private static void ListAllMonkeys()
    {
        var monkeys = MonkeyHelper.GetMonkeys();
        Console.WriteLine("\nAvailable Monkeys:");
        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine($"{nameof(Monkey.Name),-20} {nameof(Monkey.Location),-25} {nameof(Monkey.Population),-10}");
        Console.WriteLine("--------------------------------------------------------------------------------");
        foreach (var m in monkeys)
        {
            Console.WriteLine($"{m.Name,-20} {m.Location,-25} {m.Population,-10}");
        }
    }

    private static void GetMonkeyByName()
    {
        Console.Write("Enter monkey name: ");
        var name = Console.ReadLine();
        var monkey = MonkeyHelper.GetMonkeyByName(name ?? string.Empty);
        if (monkey is null)
        {
            Console.WriteLine("Monkey not found.");
            return;
        }
        PrintMonkeyDetails(monkey);
    }

    private static void GetRandomMonkey()
    {
        var monkey = MonkeyHelper.GetRandomMonkey();
        Console.WriteLine("Random Monkey:");
        PrintMonkeyDetails(monkey);
    }

    private static void PrintMonkeyDetails(Monkey m)
    {
        Console.WriteLine($"Name: {m.Name}");
        Console.WriteLine($"Location: {m.Location}");
        Console.WriteLine($"Population: {m.Population}");
        Console.WriteLine($"Details: {m.Details}");
        Console.WriteLine($"Image: {m.Image}");
        Console.WriteLine($"Coordinates: {m.Latitude}, {m.Longitude}");
    }
}
