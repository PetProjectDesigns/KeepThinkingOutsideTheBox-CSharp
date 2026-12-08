// Chapter 05 - Example 30
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with IndexOutOfRangeException.
// Note: The menu reports the error and carries on.

namespace Chapter05.Example30;

internal class Program
{
    static void Main()
    {
        int[,] matrix = new int[2, 3];

        // Error: Index out of bounds
        matrix[2, 1] = 10;
    }
}
