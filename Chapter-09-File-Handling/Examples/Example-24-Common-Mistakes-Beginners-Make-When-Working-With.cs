// Chapter 09 - Example 24
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

using System.Text;

namespace Chapter09.Example24;

internal class Program
{
    static void Main()
    {
        using (StreamWriter writer = new StreamWriter("text.txt", false, Encoding.UTF8))
        {
            writer.WriteLine("Café");
        }
    }
}
