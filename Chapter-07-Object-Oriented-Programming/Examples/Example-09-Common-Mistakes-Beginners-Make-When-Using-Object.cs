// Chapter 07 - Example 09
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example09;

class Car
{
    public int speed; // Unrestricted access can cause unintended behavior
}

internal class Program
{
    static void Main()
    {
        Car car = new Car();
        car.speed = -10;   // nothing stops this
        Console.WriteLine("Speed: " + car.speed);
    }
}
