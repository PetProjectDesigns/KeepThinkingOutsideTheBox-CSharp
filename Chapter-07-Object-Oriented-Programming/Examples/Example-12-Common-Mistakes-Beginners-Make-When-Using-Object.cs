// Chapter 07 - Example 12
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example12;

internal class Program
{
    public static int Add(int a, int b)
    {
        // Instance method, uses object context
        return a + b;
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
