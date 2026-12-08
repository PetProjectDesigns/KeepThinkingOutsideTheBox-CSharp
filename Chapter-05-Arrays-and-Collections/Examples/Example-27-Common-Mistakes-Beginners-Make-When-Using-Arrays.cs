// Chapter 05 - Example 27
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example27;

internal class Program
{
    static void Main()
    {
        int[] numbers = { 10, 20, 30 };

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine(numbers[i]);
        }
    }
}
