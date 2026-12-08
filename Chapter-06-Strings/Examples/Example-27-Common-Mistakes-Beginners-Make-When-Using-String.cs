// Chapter 06 - Example 27
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example27;

internal class Program
{
    static void Main()
    {
        string input = "hello";

        // will be considered equal despite differences in letter case
        if (input.Equals("HELLO", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Match");
        }
    }
}
