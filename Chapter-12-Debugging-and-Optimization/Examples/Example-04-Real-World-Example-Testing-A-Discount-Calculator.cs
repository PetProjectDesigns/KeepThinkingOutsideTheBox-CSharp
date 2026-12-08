// Chapter 12 - Example 04
// Section: Real-World Example: Testing A Discount Calculator
// Note: The book shows only the test method. It is placed in a test class, and NUnitLite runs it from Main.

using NUnit.Framework;

namespace Chapter12.Example04;

public class DiscountCalculator
{
public decimal ApplyDiscount(decimal price, decimal discountPercentage)
{
    if (price <= 0 || discountPercentage < 0 || discountPercentage > 100)
    throw new ArgumentException("Invalid input values.");
    return price - (price * discountPercentage / 100);
}
}

[TestFixture]
public class DiscountCalculatorTests
{
[Test]

public void ApplyDiscount_ValidInput_ReturnsDiscountedPrice()
{
    // Arrange
    decimal price = 100;
    decimal discount = 10;
    var calculator = new DiscountCalculator();

    // Act
    decimal result = calculator.ApplyDiscount(price, discount);

    // Assert
    Assert.AreEqual(90, result);
}
}

internal class Program
{
    static void Main()
    {
        // Runs the test above with NUnitLite so you can see it pass.
        new NUnitLite.AutoRun(typeof(DiscountCalculatorTests).Assembly).Execute(new[] { "--test=" + typeof(DiscountCalculatorTests).FullName, "--noresult" });
    }
}
