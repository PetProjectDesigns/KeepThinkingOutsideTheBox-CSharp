// Chapter 08 - Example 13
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example13;

internal class Program
{
    static void Main()
    {
        string input = "abc";

        if (int.TryParse(input, out int number))
        {
            Console.WriteLine("Valid number: " + number);
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }
}
