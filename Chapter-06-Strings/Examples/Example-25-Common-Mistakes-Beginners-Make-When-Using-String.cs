// Chapter 06 - Example 25
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example25;

internal class Program
{
    static void Main()
    {
        // Correct
        string path = "C:\\Users\\Name";

        // Verbatim string avoids escaping
        string verbatimPath = @"C:\Users\Name";
    }
}
