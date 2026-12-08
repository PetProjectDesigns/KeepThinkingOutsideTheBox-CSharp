// Chapter 09 - Example 09
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with FileNotFoundException.
// Note: The menu reports the error and carries on.

namespace Chapter09.Example09;

internal class Program
{
    static void Main()
    {
        StreamReader reader = new StreamReader("nonexistent.txt");

        string content = reader.ReadToEnd();
    }
}
