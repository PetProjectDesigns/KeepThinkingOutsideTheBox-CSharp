// Chapter 05 - Example 26
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with IndexOutOfRangeException.
// Note: The menu reports the error and carries on.

namespace Chapter05.Example26;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30 };

        // Error: Loops beyond array size
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(numbers[i]);
        }
    }
}
