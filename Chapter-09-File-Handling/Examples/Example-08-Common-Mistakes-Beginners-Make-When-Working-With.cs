// Chapter 09 - Example 08
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example08;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("file.txt")) File.WriteAllText("file.txt", "Hello from file.txt!");

        using (FileStream fs = new FileStream("file.txt", FileMode.Open))
        {
            // Perform file operations
        } // File stream is automatically closed here
    }
}
