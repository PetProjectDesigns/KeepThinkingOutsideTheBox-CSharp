// Chapter 02 - Example 10
// Section: Logical Operators

using System;

namespace Chapter02.Example10;

class Program
{
    static void Main()
    {
        int x = 5, y = 10;

        // Using Console.WriteLine instead of cout
        Console.WriteLine("Logical AND (x > 0 && y < 20): " + (x > 0 && y < 20)); // True
        Console.WriteLine("Logical OR (x > 10 || y < 20): " + (x > 10 || y < 20)); // True
        Console.WriteLine("Logical NOT (!x): " + (!Convert.ToBoolean(x))); // False, since x is nonzero
    }
}

/* Output shown in the book:
Logical AND (x > 0 && y < 20): 1
Logical OR (x > 10 || y < 20): 1
Logical NOT (!x): 0
*/
