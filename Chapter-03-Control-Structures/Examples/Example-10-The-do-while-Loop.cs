// Chapter 03 - Example 10
// Section: The do-while Loop

using System;

namespace Chapter03.Example10;

class Program
{
    static void Main()
    {
        // Initialize the counter variable
        int i = 1;

        do
        {
            // Print the iteration number
            Console.WriteLine($"Iteration {i}");

            // Increment the counter
            i++;

        // Loop condition
        } while (i <= 5);
    }
}

/* Output shown in the book:
Iteration 1
Iteration 2
Iteration 3
Iteration 4
Iteration 5
*/
