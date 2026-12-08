// Chapter 08 - Example 03
// Section: Throwing Exceptions

namespace Chapter08.Example03;

internal class Program
{
    static void CheckAge(int age)
    {
        if (age < 18)
        {
            throw new ArgumentException("Age must be 18 or older.");
        }
    }

    static void Main()
    {

        try
        {
            CheckAge(16); // Throws an exception
        }

        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

/* Output shown in the book:
Age must be 18 or older.
*/
