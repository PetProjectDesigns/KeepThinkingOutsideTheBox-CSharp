// Chapter 04 - Example 13
// Section: Some common mistakes beginners make when using methods in c# programming

using System;

namespace Chapter04.Example13;

class Program
{
    static void Main()
    {
        // Correct call with a string argument
        PrintName("John");
    }

    static void PrintName(string name)
    {
        Console.WriteLine("Hello, " + name);
    }
}
