// Chapter 03 - Example 31
// Section: Common Mistakes With for loops

namespace Chapter03.Example31;

internal class Program
{
    static void Main()
    {
        for (int i = 0; i <= 10; i++) // Mistake: Runs 11 times instead of 10
        {
            Console.WriteLine(i);
        }
    }
}
