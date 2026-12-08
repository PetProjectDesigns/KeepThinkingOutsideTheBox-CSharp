// Chapter 07 - Example 01
// Section: What Is an Object?

namespace Chapter07.Example01;

class Car
{
    // Attributes (fields)
    public string color;
    public int speed;

    // Behavior (methods)
    public void Accelerate()
    {
        color = "red";
        speed += 10;
    }
}

internal class Program
{
    static void Main()
    {
        // Create an object from the Car class
        Car myCar = new Car();

        // Set attributes
        myCar.color = "Red";

        // Call methods
        myCar.Accelerate();
    }
}
