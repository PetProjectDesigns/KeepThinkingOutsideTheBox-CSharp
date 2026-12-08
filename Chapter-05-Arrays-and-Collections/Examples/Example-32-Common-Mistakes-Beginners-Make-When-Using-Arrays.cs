// Chapter 05 - Example 32
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with IndexOutOfRangeException.
// Note: The menu reports the error and carries on.

namespace Chapter05.Example32;

internal class Program
{
    static void Main()
    {
        int[] numbers = new int[3];

        // Error: Array cannot resize to add new elements
        numbers[3] = 40;
    }
}
