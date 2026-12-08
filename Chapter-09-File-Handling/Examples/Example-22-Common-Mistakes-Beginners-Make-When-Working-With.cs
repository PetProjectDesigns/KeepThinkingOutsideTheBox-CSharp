// Chapter 09 - Example 22
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example22;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        if (!File.Exists("image.png")) File.WriteAllBytes("image.png", new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });

        using (FileStream fs = new FileStream("image.png", FileMode.Open))
        {
            byte[] data = new byte[fs.Length];
            fs.Read(data, 0, data.Length);
        }
    }
}
