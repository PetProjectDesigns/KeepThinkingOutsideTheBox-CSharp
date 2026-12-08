// Chapter 05 - Example 17
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example17;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30 };
        // Correct: Accesses the last element (30)
        Console.WriteLine(numbers[2]);
    }
}
