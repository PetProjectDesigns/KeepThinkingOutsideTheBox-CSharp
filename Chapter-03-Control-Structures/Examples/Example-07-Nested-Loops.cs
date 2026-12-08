// Chapter 03 - Example 07
// Section: Nested Loops

namespace Chapter03.Example07;

internal class Program
{
    static void Main()
    {
        // Outer loop
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Outer loop iteration: {i}");

            // Inner loop
            for (int j = 1; j <= 2; j++)
            {
                Console.WriteLine($"   Inner loop iteration: {j}");
            }
        }
    }
}
