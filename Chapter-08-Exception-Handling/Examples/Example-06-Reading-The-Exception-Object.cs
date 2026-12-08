// Chapter 08 - Example 06
// Section: Reading The Exception Object

using System;

namespace Chapter08.Example06;

class Program
{
    static void Main()
    {
        try
        {
            int[] scores = { 90, 85, 77 };

            // Only indexes 0, 1 and 2 exist
            Console.WriteLine(scores[10]);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Type:    " + ex.GetType().Name);
            Console.WriteLine("Message: " + ex.Message);
        }
    }
}

/* Output shown in the book:
Type:    IndexOutOfRangeException
Message: Index was outside the bounds of the array.
*/
