// Chapter 05 - Example 05
// Section: Accessing Array Elements

namespace Chapter05.Example05;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int[] numbers = { 10, 20, 30 };

        // Updates the second element to 25
        numbers[1] = 25;

        // Outputs: 25
        Console.WriteLine(numbers[1]);
    }
}
