// Chapter 04 - Example 10
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example10;

internal class Program
{
    static int GetSum(int num1, int num2)
    {
        // Corrected: Method returns an integer
        return num1 + num2;
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
