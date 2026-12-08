// Chapter 08 - Example 02
// Section: A Working Try, Catch, Finally Example

namespace Chapter08.Example02;

internal class Program
{
    static void Main()
    {
        try
        {
            int[] numbers = {1, 2, 3};

            // Throws IndexOutOfRangeException
            Console.WriteLine(numbers[5]);
        }
        // Catch the error and safely let the user know
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Error: Attempted to access an invalid index.");
        }
        // Clean up with a finally block
        finally
        {
            Console.WriteLine("Operation completed.");
        }
    }
}

/* Output shown in the book:
Error: Attempted to access an invalid index.

Operation completed.
*/
