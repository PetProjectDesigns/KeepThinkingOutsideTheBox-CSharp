// Chapter 07 - Example 02
// Section: Why Encapsulation Matters:
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter07.Example02;

class Car
{
    // Private field hidden from outside code
    private int speed;

    // Public property to safely access 
    // and modify the private field
    public int Speed
    {
        get { return speed; }

        // Restrict negative speeds to maintain 
        // valid object state
        set { 
            if (value >= 0) {
                speed = value; 
            } else {
                Console.WriteLine("Speed cannot be negative!");
            }
        }
    }
}

internal class Program
{
    static void Main()
    {
        Car myCar = new Car();
        myCar.Speed = 50;
        Console.WriteLine("Speed: " + myCar.Speed);
        myCar.Speed = -10;   // the property rejects negative values
        Console.WriteLine("Speed after trying -10: " + myCar.Speed);
    }
}
