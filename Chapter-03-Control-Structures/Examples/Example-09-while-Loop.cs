// Chapter 03 - Example 09
// Section: while Loop

using System;

namespace Chapter03.Example09;

class Program
{
    static void Main()
    {
        int i = 1;

        while (i <= 5)
        {
            Console.WriteLine($"Iteration {i}");
            i++; // Increment to avoid infinite loop
        }
    }
}
