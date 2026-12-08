// Chapter 11 - Example 20
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example20;

internal class Program
{
    static Task<int> AddNumbers(int a, int b)
    {
        // No need for 'async'
        return Task.FromResult(a + b); // No need for 'async'
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
