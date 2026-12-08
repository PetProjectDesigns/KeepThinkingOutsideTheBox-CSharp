// Chapter 04 - Example 17
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example17;

internal class Program
{
    static void PrintMessage()
    {
        Console.WriteLine("Hello, World!");
    }

    static void Main()
    {
        // Error: Needs to be called on the class, not an instance
        PrintMessage();
    }
}
