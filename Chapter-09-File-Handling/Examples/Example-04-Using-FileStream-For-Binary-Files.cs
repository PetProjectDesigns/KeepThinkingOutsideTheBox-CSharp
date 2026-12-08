// Chapter 09 - Example 04
// Section: Using FileStream For Binary Files

using System.IO;
using System;

namespace Chapter09.Example04;

class Program
{
    static void Main()
    {
        string filePath = "example.dat";

        try
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
            {
                int byteRead;
                while ((byteRead = fileStream.ReadByte()) != -1)
                {
                    // Output bytes
                    Console.Write(byteRead + " ");
                }
            }

        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("File not found: " + ex.Message);
        }
    }
}
