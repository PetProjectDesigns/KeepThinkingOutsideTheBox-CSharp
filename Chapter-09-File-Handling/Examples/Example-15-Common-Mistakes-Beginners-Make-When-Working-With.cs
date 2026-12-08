// Chapter 09 - Example 15
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example15;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("restricted.txt")) File.WriteAllText("restricted.txt", "This file is readable, so no error occurs here.");

        using (StreamReader reader = new StreamReader("restricted.txt"))
        {
            string content = reader.ReadToEnd();
        }
    }
}
