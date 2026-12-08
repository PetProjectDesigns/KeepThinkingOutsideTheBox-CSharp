// Chapter 03 - Example 25
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example25;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int grade = 75;

        if (grade >= 90)
        {
            Console.WriteLine("Excellent!");
        }
        else if (grade >= 50)
        {
            Console.WriteLine("Passed!");
        }
        else
        {
            Console.WriteLine("Failed!");
        }
    }
}
