// Chapter 08 - Example 21
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example21;

internal class Program
{
    static void Main()
    {
        string input = "abc";

        if (int.TryParse(input, out int number))
        {
            Console.WriteLine("Number: " + number);
        }
        else
        {
            Console.WriteLine("Invalid number, setting default to 0.");
            number = 0;
        }
    }
}
