// Chapter 12 - Example 02
// Section: Example Of A Test Case
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter12.Example02;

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
        Console.WriteLine(calculator.Add(5, 3));
    }
}
