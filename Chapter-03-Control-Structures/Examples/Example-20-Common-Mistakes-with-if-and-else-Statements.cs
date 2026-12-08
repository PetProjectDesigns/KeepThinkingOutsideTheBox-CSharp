// Chapter 03 - Example 20
// Section: Common Mistakes with if and else Statements

namespace Chapter03.Example20;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        int score = 85;

        if (score > 50)
        {
            Console.WriteLine("You passed.");
        }
        else if (score <= 50)
        {
            Console.WriteLine("You failed.");
        }
    }
}
