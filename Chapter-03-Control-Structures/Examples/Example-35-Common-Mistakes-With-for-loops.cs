// Chapter 03 - Example 35
// Section: Common Mistakes With for loops
// Note: This example never stops on purpose (it shows an endless loop). Press Ctrl+C to end it.

namespace Chapter03.Example35;

internal class Program
{
    static void Main()
    {
        for (int i = 1; i > 0; i++) // Mistake: Condition is always true
        {
            Console.WriteLine(i); // Runs forever
        }
    }
}
