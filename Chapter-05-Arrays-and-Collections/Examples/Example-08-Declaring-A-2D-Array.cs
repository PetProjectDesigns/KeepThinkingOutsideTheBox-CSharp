// Chapter 05 - Example 08
// Section: Declaring A 2D Array

namespace Chapter05.Example08;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 }
        };

        // Outputs: 2 (row 0, column 1)
        Console.WriteLine(matrix[0, 1]);

        // Outputs: 6 (row 1, column 2)
        Console.WriteLine(matrix[1, 2]);
    }
}
