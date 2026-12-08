// Chapter 02 - Example 04
// Section: Console.WriteLine() for Output

using System;

namespace Chapter02.Example04;

class Program
{
    static void Main()
    {
        // Print a message
        Console.WriteLine("Hello, world!");
        Console.WriteLine("Welcome to C# programming.");

        // Declare a variable
        int age = 15;
        Console.WriteLine("My age is " + age + " years old.");

        // No need for 'return 0;' in C# since Main() returns void
    }
}

/* Output shown in the book:
Hello, world!
Welcome to C# programming.
My age is 15 years old.
*/
