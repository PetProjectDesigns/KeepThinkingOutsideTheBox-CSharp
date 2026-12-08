// Chapter 09 - Example 18
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example18;

internal class Program
{
    static void Main()
    {
        string filePath = "missing.txt";

        if (File.Exists(filePath))
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string content = reader.ReadToEnd();
            }
        }
        else
        {
            Console.WriteLine("File does not exist.");
        }
    }
}
