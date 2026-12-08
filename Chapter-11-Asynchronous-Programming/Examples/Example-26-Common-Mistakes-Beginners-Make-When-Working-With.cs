// Chapter 11 - Example 26
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example26;

internal class Program
{
    static async Task MyMethod()
    {
        await Task.Delay(1000);

        // Exception can be caught
        throw new Exception("Error");
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
