// Chapter 07 - Example 08
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example08;

class Car
{
    public string color;
}

internal class Program
{
    static void Main()
    {
        // Creates an object
        Car myCar = new Car();

        // Access through the object
        myCar.color = "Red";
    }
}
