// Chapter 08 - Example 07
// Section: Checking Input Instead Of Catching It

using System;

namespace Chapter08.Example07;

class Program
{
    static void Main()
    {
        // Prompt the user on the same line and 
        // read raw text from the console 
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();

        // Safely try converting the text to an int 
        // without throwing an exception on bad input 
        if (int.TryParse(input, out int age))
        {
        // Parsing succeeded: 'age' holds the whole number 
        // and is in scope here 
            Console.WriteLine("Next year you will be " + (age + 1) + ".");
        }
        else
        {
        // Parsing failed (for example, blank text, 
        // decimals, or letters) 
            Console.WriteLine("That was not a valid whole number.");
        }
    }
}

/* Output shown in the book:
Enter your age: hello
That was not a valid whole number.
*/
