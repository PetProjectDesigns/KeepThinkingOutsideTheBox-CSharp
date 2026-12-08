// Chapter 05 - Example 18
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with IndexOutOfRangeException.
// Note: The menu reports the error and carries on.

namespace Chapter05.Example18;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3 };
        // Error: Index is out of range
        Console.WriteLine(numbers[10]);
    }
}
