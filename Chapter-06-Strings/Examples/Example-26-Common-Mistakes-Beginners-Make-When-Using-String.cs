// Chapter 06 - Example 26
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example26;

internal class Program
{
    static void Main()
    {
        string input = "hello";

        // Returns false because of case mismatch
        if (input == "HELLO")
        {
            Console.WriteLine("Match");
        }
    }
}
