// Chapter 08 - Example 12
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example12;

internal class Program
{
    static void Main()
    {
        try
        {
            // Throws FormatException
            int number = int.Parse("abc");
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Invalid input.");
        }
    }
}
