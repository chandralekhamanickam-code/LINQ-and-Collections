
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>
        {
            10, 20, 30, 40, 50, 60
        };

        // Where - Filter numbers
        var filtered = numbers.Where(n => n > 20);

        Console.WriteLine("Filtered Numbers:");
        foreach (var n in filtered)
            Console.WriteLine(n);

        // Select - Square numbers
        var selected = numbers.Select(n => n * n);

        Console.WriteLine("\nSquared Numbers:");
        foreach (var n in selected)
            Console.WriteLine(n);

        // OrderBy - Sort numbers
        var sorted = numbers.OrderBy(n => n);

        Console.WriteLine("\nSorted Numbers:");
        foreach (var n in sorted)
            Console.WriteLine(n);

        // GroupBy - Group even and odd
        var grouped = numbers.GroupBy(n => n % 2 == 0 ? "Even" : "Odd");

        Console.WriteLine("\nGrouped Numbers:");
        foreach (var group in grouped)
        {
            Console.WriteLine(group.Key + ": " +
                string.Join(", ", group));
        }

        // Aggregate - Sum and Count
        Console.WriteLine("\nTotal Sum: " + numbers.Sum());
        Console.WriteLine("Total Count: " + numbers.Count());
        Console.WriteLine("Average: " + numbers.Average());
    }
}
