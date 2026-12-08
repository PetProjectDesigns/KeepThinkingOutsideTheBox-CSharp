// Chapter 08 - Example 10
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: The book writes 10 / 0, which the compiler rejects (CS0020, division by constant zero).
// Note: A variable is used instead so the exception happens at run time, as the book describes.

namespace Chapter08.Example10;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int divisor = 0;

        try
        {
            // Throws DivideByZeroException
            int result = 10 / divisor;
        }

        catch (Exception ex)
        {
            // Too generic, lacks context
            Console.WriteLine("An error occurred.");
        }
    }
}
