// Chapter 13 - Example 04
// Section: Organizing Code Into Methods & Classes
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter13.Example04;

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}

internal class Program
{
    static void Main()
    {
        var calculator = new Calculator();
        Console.WriteLine(calculator.Add(2, 3));
    }
}
