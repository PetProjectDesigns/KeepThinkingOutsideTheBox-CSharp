// Chapter 02 - Example 21
// Section: 09. Forgetting Braces {} in Conditional Statements

namespace Chapter02.Example21;

internal class Program
{
    static void Main()
    {
        if (true)
            Console.WriteLine("Condition met");
            Console.WriteLine("This line is always executed"); // Error: Not part of the if-statement
    }
}
