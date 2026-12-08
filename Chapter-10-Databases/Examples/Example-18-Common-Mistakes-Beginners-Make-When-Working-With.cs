// Chapter 10 - Example 18
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example18;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string userInput = "Alice";

        if (!string.IsNullOrWhiteSpace(userInput))
        {
            // Proceed with query
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }
}
