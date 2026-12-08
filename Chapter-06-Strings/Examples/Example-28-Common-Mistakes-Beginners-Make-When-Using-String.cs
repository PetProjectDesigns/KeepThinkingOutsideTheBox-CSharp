// Chapter 06 - Example 28
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with NullReferenceException.
// Note: The menu reports the error and carries on.

namespace Chapter06.Example28;

internal class Program
{
    static void Main()
    {
        string input = null;
        // Error: NullReferenceException
        Console.WriteLine(input.Length);
    }
}
