// Chapter 06 - Example 09
// Section: ToLower() and ToUpper()

using System;

namespace Chapter06.Example09;

class Program
{
    static void Main()
    {
        string text = "Hello, World!";

        // Outputs: hello, world!
        Console.WriteLine(text.ToLower());

        // Outputs: HELLO, WORLD!
        Console.WriteLine(text.ToUpper());
    }
}

/* Output shown in the book:
hello, world!HELLO, WORLD!
*/
