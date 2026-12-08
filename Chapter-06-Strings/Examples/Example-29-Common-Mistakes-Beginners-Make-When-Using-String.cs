// Chapter 06 - Example 29
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example29;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string input = null;

        if (!string.IsNullOrEmpty(input))
        {
            Console.WriteLine(input.Length);
        }
    }
}
