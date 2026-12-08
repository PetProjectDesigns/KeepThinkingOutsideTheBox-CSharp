// Chapter 11 - Example 30
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example30;

internal class Program
{
    static async Task Main()
    {
        await Task.Delay(1000);

        // Executes sequentially
        await Task.Delay(2000);
    }
}
