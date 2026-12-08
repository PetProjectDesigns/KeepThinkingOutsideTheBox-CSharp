// Chapter 08 - Example 15
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example15;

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
        finally
        {
            // Close the resource
        }
    }
}
