// Chapter 08 - Example 08
// Section: Cleaning Up Automatically With using

using System.IO;
using System;

namespace Chapter08.Example08;

class Program
{
    static void Main()
    {
        try
        {
            // The file stream is disposed and closed
            // automatically at the end of this using block 
            using (StreamReader reader = new StreamReader("notes.txt"))
            {
                Console.WriteLine(reader.ReadLine());
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("The file notes.txt does not exist yet.");
        }
    }
}
