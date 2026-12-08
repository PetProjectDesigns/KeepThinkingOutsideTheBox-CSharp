// Chapter 08 - Example 05
// Section: Catching Multiple Exception Types

using System;

namespace Chapter08.Example05;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        string input = Console.ReadLine();

        try
        {
            int number = int.Parse(input);
            int result = 100 / number;
            Console.WriteLine("100 divided by " + number + " is " + result);
        }
        catch (FormatException)
        {
            // The text was not a number at all
            Console.WriteLine("That was not a whole number.");
        }
        catch (DivideByZeroException)
        {
            // The text was a number, but an unusable one
            Console.WriteLine("You cannot divide by zero.");
        }
        catch (Exception ex)
        {
            // The safety net, always last
            Console.WriteLine("Something unexpected went wrong: " + ex.Message);
        }
    }
}

/* Output shown in the book:
Enter a number: abc
That was not a whole number.
*/
