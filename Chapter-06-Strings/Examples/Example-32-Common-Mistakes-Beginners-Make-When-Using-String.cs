// Chapter 06 - Example 32
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example32;

internal class Program
{
    static void Main()
    {
        string word = "hello";
        // Correct
        string modifiedWord = 'H' + word.Substring(1);
    }
}
