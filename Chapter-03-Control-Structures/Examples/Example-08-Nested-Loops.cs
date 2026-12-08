// Chapter 03 - Example 08
// Section: Nested Loops

using System;

namespace Chapter03.Example08;

class Program
{
    static void Main()
    {
        // Outer loop: Rows
        for (int i = 1; i <= 3; i++)
        {
            // Inner loop: Columns
            for (int j = 1; j <= 4; j++)
            {
                // Print column number
                Console.Write(j + " ");
            }
            // Move to next row
            Console.WriteLine();
        }
    }
}

/* Output shown in the book:
1 2 3 4
1 2 3 4
1 2 3 4
*/
