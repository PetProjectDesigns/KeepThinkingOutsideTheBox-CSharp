// Chapter 06 - Example 33
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example33;

internal class Program
{
    static void Main()
    {
        string word = "hello";

        // Using Substring() to manually change the first character
        string modifiedWord1 = "H" + word.Substring(1);

        // Using Replace() to change 'h' to 'H'
        string modifiedWord2 = word.Replace("h", "H");

        // Output: Hello (with both methods
        Console.WriteLine(modifiedWord1);
        Console.WriteLine(modifiedWord2);
    }
}
