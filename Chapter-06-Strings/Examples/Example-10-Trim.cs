// Chapter 06 - Example 10
// Section: Trim

using System;

namespace Chapter06.Example10;

class Program
{
    static void Main()
    {
        string input = "   C# Programming   ";

        // Remove leading and trailing spaces
        string trimmedInput = input.Trim();

        // Output the trimmed string
        Console.WriteLine($"Original: \"{input}\"");
        Console.WriteLine($"Trimmed: \"{trimmedInput}\"");
    }
}

/* Output shown in the book:
Original: "   C# Programming   "Trimmed: "C# Programming"
*/
