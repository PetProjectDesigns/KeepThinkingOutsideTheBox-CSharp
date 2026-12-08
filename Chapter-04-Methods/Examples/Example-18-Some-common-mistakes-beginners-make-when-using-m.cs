// Chapter 04 - Example 18
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example18;

internal class Program
{
    static void PrintMessage()
    {
        Console.WriteLine("Hello, World!");
    }

    static void Main()
    {
        // Corrected, called on the class
        Program.PrintMessage();
    }
}
