// Chapter 11 - Example 21
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example21;

internal class Program
{
    static async Task Main()
    {
        await Task.Delay(1000);

        // Blocks the thread
        Task.Delay(2000).Wait();
    }
}
