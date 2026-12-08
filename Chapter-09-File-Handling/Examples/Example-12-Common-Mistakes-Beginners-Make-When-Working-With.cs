// Chapter 09 - Example 12
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example12;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("file.txt")) File.WriteAllText("file.txt", "Hello from file.txt!");

        string filePath = Path.Combine(Environment.CurrentDirectory, "file.txt");
        using (StreamReader reader = new StreamReader(filePath))
        {
            string content = reader.ReadToEnd();
        }
    }
}
