// Chapter 04 - Example 11
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example11;

internal class Program
{
    static int AddNumbers(int num1, int num2)
    {
        return num1 + num2;
    }

    static void Main()
    {
        // Mistake: Ignoring the return value
        AddNumbers(3, 5);
    }
}
