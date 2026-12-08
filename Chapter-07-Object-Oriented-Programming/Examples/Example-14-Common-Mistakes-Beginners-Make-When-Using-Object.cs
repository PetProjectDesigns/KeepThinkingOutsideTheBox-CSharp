// Chapter 07 - Example 14
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example14;

class Car
{
    // Direct access, prone to misuse
    public int speed;
}

internal class Program
{
    static void Main()
    {
        Car myCar = new Car();

        // Invalid value
        myCar.speed = -10;
    }
}
