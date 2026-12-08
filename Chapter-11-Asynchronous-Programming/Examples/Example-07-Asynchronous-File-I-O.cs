// Chapter 11 - Example 07
// Section: Asynchronous File I/O:

using System.IO;
using System.Threading.Tasks;
using System;

namespace Chapter11.Example07;

class Program
{
    static async Task Main()
    {
        string filePath = "example.txt";

        // Write to a file asynchronously
        await File.WriteAllTextAsync(filePath, "Hello, File!");

        // Read from a file asynchronously
        string content = await File.ReadAllTextAsync(filePath);

        Console.WriteLine(content);
    }
}
