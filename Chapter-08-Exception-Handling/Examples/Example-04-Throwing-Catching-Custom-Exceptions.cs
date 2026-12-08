// Chapter 08 - Example 04
// Section: Throwing & Catching Custom Exceptions

namespace Chapter08.Example04;

class AgeException : Exception
{
    public AgeException(string message) : base(message) { }
}

internal class Program
{
    static void ValidateAge(int age)
    {
        if (age < 18)
        {
            throw new AgeException("Custom Exception: Age must be 18 or older.");
        }
    }

    static void Main()
    {

        try
        {
            ValidateAge(16); // Throws the custom exception
        }

        catch (AgeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

/* Output shown in the book:
Custom Exception: Age must be 18 or older.
*/
