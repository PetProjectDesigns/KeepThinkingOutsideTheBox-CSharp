// Chapter 09 - Example 02
// Section: Writing To A Text File

using System.IO;
using System;

namespace Chapter09.Example02;

class Program
{
    static void Main()
    {
        string filePath = "output.txt";

        try
        {
        using (StreamWriter writer = new StreamWriter(filePath))
            {
            // Write a single line
            writer.WriteLine("Hello, World!");
            writer.WriteLine("This is a C# text file example.");
            }
            Console.WriteLine("Data written to file successfully.");
        }
        catch (IOException ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}
