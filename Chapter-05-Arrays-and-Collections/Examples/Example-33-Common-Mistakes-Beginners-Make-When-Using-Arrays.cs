// Chapter 05 - Example 33
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example33;

internal class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 10, 20, 30 };

        // Adds a new element dynamically
        numbers.Add(40);
    }
}
