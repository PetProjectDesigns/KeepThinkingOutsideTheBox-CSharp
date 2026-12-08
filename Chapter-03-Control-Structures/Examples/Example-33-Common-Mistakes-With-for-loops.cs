// Chapter 03 - Example 33
// Section: Common Mistakes With for loops
// Note: This example never stops on purpose (it shows an endless loop). Press Ctrl+C to end it.

namespace Chapter03.Example33;

internal class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; ) // Mistake: No increment
        {
            Console.WriteLine(i); // This will run indefinitely
        }
    }
}
