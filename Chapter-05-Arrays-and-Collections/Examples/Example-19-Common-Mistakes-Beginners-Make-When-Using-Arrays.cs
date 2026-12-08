// Chapter 05 - Example 19
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example19;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3 };
        int index = 1; // Example index value

        if (index >= 0 && index < numbers.Length)
        {
            Console.WriteLine(numbers[index]); // Output: 2
        }
    }
}
