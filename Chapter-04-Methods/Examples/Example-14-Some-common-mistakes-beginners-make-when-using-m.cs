// Chapter 04 - Example 14
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example14;

internal class Program
{
    static string name; // Global variable (a field of the class, so every method can see it)

    static void SetName()
    {
        name = "Alice";
    }

    static void Main()
    {
        SetName();

        Console.WriteLine(name); // Accessible and prints "Alice"
    }
}
