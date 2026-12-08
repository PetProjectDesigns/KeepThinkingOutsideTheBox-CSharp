// Chapter 02 - Example 16
// Section: Common Mistakes in C# programming

namespace Chapter02.Example16;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();
        Console.WriteLine ("Hello, " + name + "!");
    }
}
