// Chapter 04 - Example 07
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example07;

internal class Program
{
    static void PrintMessage()
    {
        Console.WriteLine("Hello, World!");
    }
    // Mistake: Method is defined but never called

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
