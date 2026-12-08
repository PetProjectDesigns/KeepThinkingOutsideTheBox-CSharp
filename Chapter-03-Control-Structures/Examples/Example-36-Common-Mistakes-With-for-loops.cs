// Chapter 03 - Example 36
// Section: Common Mistakes With for loops

namespace Chapter03.Example36;

internal class Program
{
    static void Main()
    {
        for (int i = 1; i <= 10; i++) // Correct: Stops at 10
        {
            Console.WriteLine(i);
        }
    }
}
