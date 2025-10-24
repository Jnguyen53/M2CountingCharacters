namespace CounterThings;

using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Step 1: Prompt user for input
        Console.WriteLine("Enter a string:");
        string input = Console.ReadLine();

        // Step 2: Convert to lowercase (case-insensitive)
        input = input.ToLower();

        // Step 3: Create dictionary to store character counts
        Dictionary<char, int> charCounts = new Dictionary<char, int>();

        // Step 4: Count alphabetic characters
        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                if (charCounts.ContainsKey(c))
                    charCounts[c]++;
                else
                    charCounts[c] = 1;
            }
        }

        // Step 5: Ask user how to sort results
        Console.WriteLine("\nHow would you like to sort the results?");
        Console.WriteLine("Type 'A' for alphabetical order or 'F' for frequency order:");
        string sortChoice = Console.ReadLine().ToUpper();

        // Step 6: Display results
        Console.WriteLine("\nCharacter counts:");

        IEnumerable<KeyValuePair<char, int>> sortedResults;

        if (sortChoice == "F")
        {
            // Sort by frequency (highest → lowest), then by letter
            sortedResults = charCounts.OrderByDescending(x => x.Value).ThenBy(x => x.Key);
        }
        else
        {
            // Default: Sort alphabetically (A → Z)
            sortedResults = charCounts.OrderBy(x => x.Key);
        }

        foreach (var pair in sortedResults)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}
