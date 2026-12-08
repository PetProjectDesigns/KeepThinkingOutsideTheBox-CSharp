// Chapter 04 - Example 15
// Section: Some common mistakes beginners make when using methods in c# programming

namespace Chapter04.Example15;

internal class Program
{
    static int Factorial(int n)
    {
        // Error: No base case, infinite recursion
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
