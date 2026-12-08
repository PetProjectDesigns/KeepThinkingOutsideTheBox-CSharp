// Chapter 03 - Example 28
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example28;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int age = 20;

        int adultAge = 0;
        if (age > 18)
        {
            adultAge = age;
        }
        Console.WriteLine(adultAge);
    }
}
