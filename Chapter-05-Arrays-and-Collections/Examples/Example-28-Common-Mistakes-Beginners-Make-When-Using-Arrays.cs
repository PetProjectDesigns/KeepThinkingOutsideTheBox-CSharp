// Chapter 05 - Example 28
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example28;

internal class Program
{
    static void Main()
    {
        int[] numbers = new int[3];

        // Outputs 0, not an uninitialized state
        Console.WriteLine(numbers[1]);
    }
}
