// Chapter 11 - Example 15
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example15;

internal class Program
{
    static async Task Main()
    {
        // Non-blocking
        await Task.Delay(1000);

        string result = await Task.Run(() => "Hello");
    }
}
