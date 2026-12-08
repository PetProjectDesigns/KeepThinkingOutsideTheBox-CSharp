// Chapter 07 - Example 19
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example19;

interface IVehicle
{
    void Drive();
}


// Forgetting to implement the interface
class Car { }

internal class Program
{
    static void Main()
    {
        Car car = new Car();
        Console.WriteLine("Car is an IVehicle: " + (car is IVehicle));
    }
}
