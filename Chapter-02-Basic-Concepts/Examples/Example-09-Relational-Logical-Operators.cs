// Chapter 02 - Example 09
// Section: Relational & Logical Operators

using System;

namespace Chapter02.Example09;

class Program
{
    static void Main()
    {
        int a = 10, b = 20;

        // Using Console.WriteLine instead of cout
        Console.WriteLine("Is a equal to b? " + (a == b));
        Console.WriteLine("Is a not equal to b? " + (a != b));
        Console.WriteLine("Is a less than b? " + (a < b));
        Console.WriteLine("Is a greater than b? " + (a > b));
        Console.WriteLine("Is a less than or equal to b? " + (a <= b));
        Console.WriteLine("Is a greater than or equal to b? " + (a >= b));
    }
}

/* Output shown in the book:
Is a equal to b? 0
Is a not equal to b? 1
Is a less than b? 1
Is a greater than b? 0
Is a less than or equal to b? 1
Is a greater than or equal to b? 0
*/
