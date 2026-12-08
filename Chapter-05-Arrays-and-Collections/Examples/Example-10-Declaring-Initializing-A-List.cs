// Chapter 05 - Example 10
// Section: Declaring & Initializing A List:

namespace Chapter05.Example10;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        // Creates an empty list of integers
        List<int> numbers = new List<int>();

        // Adds an element
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        // Outputs: 20
        Console.WriteLine(numbers[1]);
    }
}
