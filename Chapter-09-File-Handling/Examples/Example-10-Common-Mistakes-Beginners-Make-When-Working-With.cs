// Chapter 09 - Example 10
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example10;

internal class Program
{
    static void Main()
    {
        try
        {
            using (StreamReader reader = new StreamReader("nonexistent.txt"))
            {
                string content = reader.ReadToEnd();
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("File not found: " + ex.Message);
        }
        catch (IOException ex)
        {
            Console.WriteLine("An error occurred while accessing the file: " + ex.Message);
        }
    }
}
