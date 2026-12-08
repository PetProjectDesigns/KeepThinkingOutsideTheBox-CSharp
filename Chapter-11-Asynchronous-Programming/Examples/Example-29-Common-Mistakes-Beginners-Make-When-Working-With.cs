// Chapter 11 - Example 29
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example29;

internal class Program
{
    static int CalculateSum(int a, int b)
    {
        // Keep this method synchronous
        return a + b;
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
