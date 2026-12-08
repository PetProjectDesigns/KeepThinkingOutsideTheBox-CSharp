// Chapter 03 - Example 13
// Section: Continue Statement

using System;

namespace Chapter03.Example13;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
            {
                continue; // Skip iteration when i is 3
            }
            Console.WriteLine($"Iteration {i}");
        }
    }
}

/* Output shown in the book:
Iteration 1
Iteration 2
Iteration 4
Iteration 5
*/
