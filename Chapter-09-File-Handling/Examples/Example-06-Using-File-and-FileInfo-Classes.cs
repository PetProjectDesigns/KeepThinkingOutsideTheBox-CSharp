// Chapter 09 - Example 06
// Section: Using File and FileInfo Classes

using System.IO;
using System;

namespace Chapter09.Example06;

class Program
{
    static void Main()
    {
        string filePath = "example.txt";

        if (File.Exists(filePath))
        {
            FileInfo fileInfo = new FileInfo(filePath);
            Console.WriteLine("File exists.");
            Console.WriteLine("File size: " + fileInfo.Length + " bytes");
            Console.WriteLine("Creation time: " + fileInfo.CreationTime);
        }
        else
        {
            Console.WriteLine("File does not exist.");
        }
    }
}
