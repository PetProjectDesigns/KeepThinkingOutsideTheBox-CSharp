// Chapter 09 - Example 01
// Section: Reading From A Text File

using System.IO;
using System;

namespace Chapter09.Example01;

class Program
{
    static void Main()
    {
        string filePath = "example.txt";

        try
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
            string line;
            while ((line = reader.ReadLine()) != null)
                {
                    // Print each line to the console
                    Console.WriteLine(line);
                }
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("File not found: " + ex.Message);
        }
    }
}
