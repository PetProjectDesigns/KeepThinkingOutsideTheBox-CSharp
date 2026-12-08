// Chapter 02 - Example 08
// Section: Arithmetic Operators

using System;

namespace Chapter02.Example08;

class Program
{
    static void Main()
    {
        int a = 10, b = 5;

        // Using Console.WriteLine instead of cout
        Console.WriteLine("Addition: " + (a + b));
        Console.WriteLine("Subtraction: " + (a - b));
        Console.WriteLine("Multiplication: " + (a * b));
        Console.WriteLine("Division: " + (a / b));
        Console.WriteLine("Modulus: " + (a % b));
    }
}

/* Output shown in the book:
Addition: 15
Subtraction: 5
Multiplication: 50
Division: 2
Modulus: 0
*/
