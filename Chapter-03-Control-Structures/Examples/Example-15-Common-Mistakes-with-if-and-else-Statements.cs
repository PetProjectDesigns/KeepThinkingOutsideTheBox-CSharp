// Chapter 03 - Example 15
// Section: Common Mistakes with if and else Statements

namespace Chapter03.Example15;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int age = 20;

        if (age > 18)
            Console.WriteLine("You are an adult.");

            Console.WriteLine("Welcome!"); // Error: Always runs, not part of the `if`
    }
}
