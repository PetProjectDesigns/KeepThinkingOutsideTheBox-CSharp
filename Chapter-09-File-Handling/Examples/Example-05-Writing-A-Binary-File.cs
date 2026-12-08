// Chapter 09 - Example 05
// Section: Writing A Binary File

using System.IO;
using System;

namespace Chapter09.Example05;

class Program
{
    static void Main()
    {
        string filePath = "output.dat";

        using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
        {
            for (int i = 0; i < 10; i++)
            {
                // Write byte values 0 to 9
                fileStream.WriteByte((byte)i);
            }
        }
        Console.WriteLine("Binary file created successfully.");
    }
}
