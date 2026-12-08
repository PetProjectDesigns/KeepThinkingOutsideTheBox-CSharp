// Chapter 08 - Example 22
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: The book shows only the catch block. A try block is added so this runs.

namespace Chapter08.Example22;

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
            Console.WriteLine("An error occurred.");
        }
    }
}
