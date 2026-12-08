// Chapter 05 - Example 16
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with IndexOutOfRangeException.
// Note: The menu reports the error and carries on.

namespace Chapter05.Example16;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30 };
        // Error: Index out of bounds, can only write [0], [1] or [2]
        Console.WriteLine(numbers[3]);
    }
}
