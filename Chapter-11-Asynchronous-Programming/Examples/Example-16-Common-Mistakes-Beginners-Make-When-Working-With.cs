// Chapter 11 - Example 16
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example16;

internal class Program
{
    static async Task MyMethod()
    {
        await Task.Delay(1000);
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
