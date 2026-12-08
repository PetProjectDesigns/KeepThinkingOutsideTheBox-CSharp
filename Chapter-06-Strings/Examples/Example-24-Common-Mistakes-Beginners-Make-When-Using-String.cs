// Chapter 06 - Example 24
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example24;

internal class Program
{
    static void Main()
    {
        var builder = new System.Text.StringBuilder();
        for (int i = 0; i < 5; i++)
        {
            builder.Append(i.ToString());
        }
        string result = builder.ToString();
    }
}
