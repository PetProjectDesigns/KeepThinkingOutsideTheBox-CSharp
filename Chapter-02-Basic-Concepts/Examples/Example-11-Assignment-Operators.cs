// Chapter 02 - Example 11
// Section: Assignment Operators

using System;

namespace Chapter02.Example11;

class Program
{
    static void Main()
    {
        int x = 10; // Initial value

        Console.WriteLine($"Initial value of x: {x}");

        x = 5;  // Simple assignment
        Console.WriteLine($"After x = 5: {x}");

        x += 3; // Addition assignment
        Console.WriteLine($"After x += 3: {x}");

        x -= 2; // Subtraction assignment
        Console.WriteLine($"After x -= 2: {x}");

        x *= 4; // Multiplication assignment
        Console.WriteLine($"After x *= 4: {x}");

        x /= 2; // Division assignment
        Console.WriteLine($"After x /= 2: {x}");

        x %= 3; // Modulo assignment
        Console.WriteLine($"After x %= 3: {x}");
    }
}

/* Output shown in the book:
Initial value of x: 10
After x = 5: 5
After x += 3: 8
After x -= 2: 6
After x *= 4: 24
After x /= 2: 12
After x %= 3: 0
*/
