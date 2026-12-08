// Chapter 08 - Example 14
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example14;

internal class Program
{
    static void Main()
    {
        try
        {
            // Open a file or database connection
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred.");
        }
        // Forgetting to close the resource (e.g., file or database)
    }
}
