// Chapter 02 - Example 19
// Section: Common Mistakes in C# programming

using System;

namespace Chapter02.Example19;

class Program
{
    // Declared at the class level
    // Accessible in all methods
    static int value = 10;

    static void Main()
    {
        Console.WriteLine(value);
    }

    static void PrintValue()
    {
        Console.WriteLine(value);
    }
}
