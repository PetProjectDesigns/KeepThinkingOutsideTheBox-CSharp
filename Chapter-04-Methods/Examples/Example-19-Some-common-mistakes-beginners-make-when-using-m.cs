// Chapter 04 - Example 19
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example19;

internal class Program
{
    static void ProcessData()
    {
        // Performing multiple unrelated tasks in a single method
        Console.WriteLine("Task 1");
        Console.WriteLine("Task 2");
        Console.WriteLine("Task 3");
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
