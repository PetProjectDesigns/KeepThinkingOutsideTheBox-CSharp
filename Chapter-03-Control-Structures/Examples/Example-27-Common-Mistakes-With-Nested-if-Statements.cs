// Chapter 03 - Example 27
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example27;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string day = "Monday";
        int time = 9;

        if (day == "Monday" && time < 12)
        {
            Console.WriteLine("Good morning!");
        }
        else if (day == "Monday" && time >= 12)
        {
            Console.WriteLine("Good afternoon!");
        }
    }
}
