// Chapter 12 - Example 05
// Section: Common Mistakes Beginners Make When Learning & Practicing Debugging And Testing In C# programming
// Note: The book shows only the type definitions. A short Main was added so you can run this.

namespace Chapter12.Example05;

class Car
{
    private int speed;

    public int Speed
    {
        get { return speed; }
        // Restrict invalid values
        set { if (value >= 0) speed = value; }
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
