// Chapter 03 - Example 18
// Section: Common Mistakes with if and else Statements

namespace Chapter03.Example18;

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
        else
        {
            Console.WriteLine("Good luck next time.");
            Console.WriteLine("You can retake the test.");
        }
    }
}
