// Chapter 04 - Example 22
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example22;

internal class Program
{
    static void PrintMessage(string message) { Console.WriteLine(message); }

    static void PrintMessage(int number) { Console.WriteLine("Number: " + number); }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
