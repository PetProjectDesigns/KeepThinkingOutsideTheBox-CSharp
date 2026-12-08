// Chapter 06 - Example 12
// Section: Contains

using System;

namespace Chapter06.Example12;

class Program
{
    static void Main()
    {
        string sentence = "Hello, World!";

        // Check if the sentence contains "World"
        if (sentence.Contains("World"))
        {
            // The sentence does contains "World"
            Console.WriteLine("The word 'World' exists in the string.");
        }
        else
        {
            // The sentence does NOT contains "World"
            Console.WriteLine("The word 'World' is not found in the string.");
        }
    }
}

/* Output shown in the book:
The word 'World' exists in the string.
*/
