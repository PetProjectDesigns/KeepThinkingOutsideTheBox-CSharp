// Chapter 11 - Example 19
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example19;

internal class Program
{
    static async Task<int> AddNumbers(int a, int b)
    {
        // No asynchronous operation here
        return a + b;
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
