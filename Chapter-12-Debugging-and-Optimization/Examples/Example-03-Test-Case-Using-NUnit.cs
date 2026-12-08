// Chapter 12 - Example 03
// Section: Test Case (Using NUnit):
// Note: Calculator is added so the test has something to test. NUnitLite runs it from Main.

using NUnit.Framework;

namespace Chapter12.Example03;

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}


[TestFixture]
public class CalculatorTests
{
    [Test]

    public void Add_ReturnsCorrectSum()
    {
        // Arrange
        int a = 5;
        int b = 3;
        var calculator = new Calculator();

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.AreEqual(8, result); 
        // Check if the sum is correct
    }
}

internal class Program
{
    static void Main()
    {
        // Runs the test above with NUnitLite so you can see it pass.
        new NUnitLite.AutoRun(typeof(CalculatorTests).Assembly).Execute(new[] { "--test=" + typeof(CalculatorTests).FullName, "--noresult" });
    }
}
