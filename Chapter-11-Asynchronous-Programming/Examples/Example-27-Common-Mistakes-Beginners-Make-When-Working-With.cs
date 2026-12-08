// Chapter 11 - Example 27
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example27;

internal class Program
{
    static async Task Main()
    {
        // Default behavior
        await Task.Delay(1000);
    }
}
