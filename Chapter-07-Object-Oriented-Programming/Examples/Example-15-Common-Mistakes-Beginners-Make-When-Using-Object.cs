// Chapter 07 - Example 15
// Section: Common Mistakes Beginners Make When Using Object-Oriented Programming (OOP) In C# programming

namespace Chapter07.Example15;


class Car
{
    private int speed;

    public int Speed
    {
        get { return speed; }
        set { if (value >= 0) speed = value; } // Validates input
    }
}

internal class Program
{
    static void Main()
    {
        // Allows different types
        object[] mixedArray = { 1, "text", true };
    }
}
