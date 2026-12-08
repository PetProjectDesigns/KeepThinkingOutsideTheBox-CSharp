// Chapter 02 - Example 03
// Section: Nullable Types

using System;

namespace Chapter02.Example03;

class Program
{
    static void Main()
    {
        // --- Basic data types

        // Integer type (whole number)
        int myInteger = 25;
        // Floating point type
        // Note the 'f' suffix for float literals
        float myFloat = 5.99f;

        // Double-precision floating point type
        double myDouble = 3.1415926535;

        // Character type
        char myChar = 'A';

        // Boolean type
        bool myBoolean = true;

        // String type
        string myString = "Hello";

        // Print values
        Console.WriteLine("Integer: " + myInteger);
        Console.WriteLine("Float: " + myFloat);
        Console.WriteLine("Double: " + myDouble);
        Console.WriteLine("Character: " + myChar);
        Console.WriteLine("Boolean: " + myBoolean);
        Console.WriteLine("String: " + myString);
    }
}

/* Output shown in the book:
Integer: 25
Float: 5.99
Double: 3.141592653500
Character: A
Integer: 42
*/
