// Chapter 07 - Example 11
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example11;

class Calculator
{
    public static int Add(int a, int b)
    {
        return a + b;
    }
}

internal class Program
{
    static void Main()
    {

        // Error: Static methods cannot use objects
        Calculator calc = new Calculator();
    }
}
