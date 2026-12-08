// Chapter 09 - Example 23
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example23;

internal class Program
{
    static void Main()
    {
        using (StreamWriter writer = new StreamWriter("text.txt"))
        {
            // May not handle special characters correctly
            writer.WriteLine("Café");
        }
    }
}
