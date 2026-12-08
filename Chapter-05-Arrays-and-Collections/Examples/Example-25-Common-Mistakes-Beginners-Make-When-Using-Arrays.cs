// Chapter 05 - Example 25
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example25;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int[] numbers = { 10, 20, 30 };

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}
