// Chapter 06 - Example 34
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example34;

internal class Program
{
    static void Main()
    {
        string userInput = Console.ReadLine();

        // May output unintended characters or whitespace
        Console.WriteLine("Your input: " + userInput);
    }
}
