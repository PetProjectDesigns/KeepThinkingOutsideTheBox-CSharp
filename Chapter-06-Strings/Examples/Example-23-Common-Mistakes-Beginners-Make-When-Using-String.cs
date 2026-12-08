// Chapter 06 - Example 23
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example23;

internal class Program
{
    static void Main()
    {
        string result = "";
        for (int i = 0; i < 5; i++)
        {
            // Inefficient: Creates new strings repeatedly
            result += i.ToString();
        }
    }
}
