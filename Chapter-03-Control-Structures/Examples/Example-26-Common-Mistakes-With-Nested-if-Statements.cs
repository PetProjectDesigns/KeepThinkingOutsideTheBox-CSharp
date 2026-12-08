// Chapter 03 - Example 26
// Section: Common Mistakes With Nested if Statements

namespace Chapter03.Example26;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string day = "Monday";
        int time = 9;

        if (day == "Monday")
        {
            if (time < 12)
            {
                Console.WriteLine("Good morning!");
            }
            else
            {
                Console.WriteLine("Good afternoon!");
            }
        }
    }
}
