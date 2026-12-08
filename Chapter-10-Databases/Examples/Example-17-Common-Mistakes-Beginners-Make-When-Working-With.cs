// Chapter 10 - Example 17
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example17;

internal class Program
{
    static void Main()
    {
        // Accepting raw input without validation
        Console.WriteLine("Type a name:");
        string userInput = Console.ReadLine();
    }
}
