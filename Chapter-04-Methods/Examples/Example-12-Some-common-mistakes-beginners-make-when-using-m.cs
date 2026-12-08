// Chapter 04 - Example 12
// Section: Some common mistakes beginners make when using methods in c# programming

using System;

namespace Chapter04.Example12;

class Program
{
    static void Main()
    {
        // Store the return value
        int result = AddNumbers(3, 5);

        // Print the result
        Console.WriteLine($"Sum: {result}");
    }

    static int AddNumbers(int num1, int num2)
    {
        return num1 + num2;
    }
}
