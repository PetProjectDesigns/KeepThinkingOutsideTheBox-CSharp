// Chapter 11 - Example 31
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example31;

internal class Program
{
    static async Task Main()
    {
        // Runs both tasks simultaneously
        await Task.WhenAll(Task.Delay(1000), Task.Delay(2000));
    }
}
