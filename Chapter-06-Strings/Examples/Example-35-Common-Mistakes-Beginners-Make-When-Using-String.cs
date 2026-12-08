// Chapter 06 - Example 35
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example35;

internal class Program
{
    static void Main()
    {
        string userInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(userInput))
        {
            Console.WriteLine("Your input: " + userInput.Trim());
        }
    }
}
