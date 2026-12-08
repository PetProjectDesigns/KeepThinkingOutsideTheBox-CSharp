// Chapter 04 - Example 16
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example16;

internal class Program
{
    static int Factorial(int n)
    {
        if (n == 1) // Base case
            return 1;
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
