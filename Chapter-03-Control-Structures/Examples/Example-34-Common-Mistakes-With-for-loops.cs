// Chapter 03 - Example 34
// Section: Common Mistakes With for loops

namespace Chapter03.Example34;

internal class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++) // Correct: Proper increment step
        {
            Console.WriteLine(i);
        }
    }
}
