// Chapter 04 - Example 21
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example21;

internal class Program
{
    static void PrintMessage(string message) { Console.WriteLine(message); }

    // Ambiguity in some cases
    static void PrintMessage() { Console.WriteLine("Hello!"); }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
