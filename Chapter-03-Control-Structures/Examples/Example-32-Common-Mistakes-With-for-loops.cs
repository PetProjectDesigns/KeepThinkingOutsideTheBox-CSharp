// Chapter 03 - Example 32
// Section: Common Mistakes With for loops

namespace Chapter03.Example32;

internal class Program
{
    static void Main()
    {
        for (int i = 0; i < 10; i++) // Correct: Runs exactly 10 times
        {
            Console.WriteLine(i);
        }
    }
}
