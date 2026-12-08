// Chapter 09 - Example 19
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example19;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("file.txt")) File.WriteAllText("file.txt", "Hello from file.txt!");

        using (StreamReader reader = new StreamReader("file.txt"))
        {
            int character;
            while ((character = reader.Read()) != -1)
            {
                Console.Write((char)character);
            }
        }
    }
}
