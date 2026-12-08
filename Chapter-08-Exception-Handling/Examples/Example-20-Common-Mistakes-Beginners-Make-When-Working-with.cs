// Chapter 08 - Example 20
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: number is declared before the try block, so the catch block can set a default value.

namespace Chapter08.Example20;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int number;

        try
        {
            // Throws FormatException
            number = int.Parse("abc");
        }
        catch (FormatException)
        {
            number = 0; // Set a default value
        }
    }
}
