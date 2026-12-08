// Chapter 09 - Example 13
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming

namespace Chapter09.Example13;

internal class Program
{
    static void Main()
    {
        using (FileStream fs = new FileStream("data.txt", FileMode.Create))
        {
            // Overwrites existing file
        }
    }
}
