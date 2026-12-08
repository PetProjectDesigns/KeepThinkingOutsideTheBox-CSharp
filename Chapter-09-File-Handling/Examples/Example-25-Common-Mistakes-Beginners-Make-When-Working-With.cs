// Chapter 09 - Example 25
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example25;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("file.txt")) File.WriteAllText("file.txt", "Hello from file.txt!");

        FileStream fs = new FileStream("file.txt", FileMode.Create);
        StreamWriter writer = new StreamWriter(fs);
        writer.WriteLine("Hello");
        writer.Close();
        fs.Close();
    }
}
