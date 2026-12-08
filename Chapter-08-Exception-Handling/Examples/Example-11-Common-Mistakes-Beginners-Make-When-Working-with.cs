// Chapter 08 - Example 11
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: The book writes 10 / 0, which the compiler rejects (CS0020, division by constant zero).
// Note: A variable is used instead so the exception happens at run time, as the book describes.

namespace Chapter08.Example11;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int divisor = 0;

        try
        {
            int result = 10 / divisor;
        }

        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Cannot divide by zero.");
        }

        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }
    }
}
