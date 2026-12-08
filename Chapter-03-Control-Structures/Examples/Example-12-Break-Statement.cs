// Chapter 03 - Example 12
// Section: Break Statement

using System;

namespace Chapter03.Example12;

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
            {
                break; // Exit loop when i is 3
            }
            Console.WriteLine($"Iteration {i}");
        }
    }
}

/* Output shown in the book:
Iteration 1
Iteration 2
*/
