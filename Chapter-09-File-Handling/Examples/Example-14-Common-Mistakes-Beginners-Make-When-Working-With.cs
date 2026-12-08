// Chapter 09 - Example 14
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example14;

internal class Program
{
    static void Main()
    {
        string filePath = "data.txt";

        if (!File.Exists(filePath))
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                // Create a new file
            }
        }
        else
        {
            Console.WriteLine("File already exists.");
        }
    }
}
