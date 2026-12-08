// Chapter 05 - Example 31
// Section: Common Mistakes Beginners Make When Using Arrays In C# Programming

namespace Chapter05.Example31;

internal class Program
{
    static void Main()
    {
        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };

        // Access element in second row, third column
        Console.WriteLine(matrix[1, 2]);
    }
}
