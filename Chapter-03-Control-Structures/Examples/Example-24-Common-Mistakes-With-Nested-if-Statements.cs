// Chapter 03 - Example 24
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example24;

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
        if (grade >= 50)
        {
            Console.WriteLine("Passed!"); // Error: "Passed" can overlap with "Excellent"
        }
    }
}
