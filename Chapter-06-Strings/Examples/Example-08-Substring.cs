// Chapter 06 - Example 08
// Section: Substring

using System;

namespace Chapter06.Example08;

class Program
{
    static void Main()
    {
        string sentence = "Welcome to C# programming!";

        // Extract "C#" from the sentence
        string part = sentence.Substring(11, 2);

        // Output the extracted substring
        Console.WriteLine($"Extracted part: {part}");
    }
}
