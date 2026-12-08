// Chapter 06 - Example 22
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example22;

internal class Program
{
    static void Main()
    {
        string name = "John";
        name = name.ToUpper(); // Correct: Now `name` contains "JOHN"
    }
}
