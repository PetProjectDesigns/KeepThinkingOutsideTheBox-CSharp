// Chapter 03 - Example 29
// Section: Common Mistakes With for loops

namespace Chapter03.Example29;

internal class Program
{
    static void Main()
    {
        for (int i = 1; i > 10; i++) // Mistake: Condition is always false
        {
            Console.WriteLine(i); // This code will never execute
        }
    }
}
