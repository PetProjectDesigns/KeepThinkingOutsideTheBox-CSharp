// Chapter 05 - Example 22
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example22;

internal class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3 };

        // Correct: Adds an element
        numbers.Add(4);
    }
}
