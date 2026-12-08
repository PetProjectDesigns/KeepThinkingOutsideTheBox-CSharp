// Chapter 11 - Example 24
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example24;

internal class Program
{
    static async Task Main()
    {
        // Ensures the task completes before proceeding
        await Task.Delay(1000);
    }
}
