// Chapter 03 - Example 23
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example23;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int age = 20;

        if (age > 18 && age < 60)
        {
            Console.WriteLine("You are an adult.");
        }
    }
}
