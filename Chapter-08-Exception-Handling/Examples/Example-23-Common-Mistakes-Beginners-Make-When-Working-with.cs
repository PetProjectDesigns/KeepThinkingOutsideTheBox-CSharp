// Chapter 08 - Example 23
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: The book shows only the catch block. A try block is added so this runs.

namespace Chapter08.Example23;

internal class Program
{
    static void Main()
    {
        try
        {
            int.Parse("not a number");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");

            // Example log
            System.IO.File.AppendAllText("error_log.txt", ex.ToString());
        }
    }
}
