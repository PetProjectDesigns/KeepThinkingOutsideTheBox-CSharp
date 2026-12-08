// Chapter 11 - Example 22
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example22;

internal class Program
{
    static async Task Main()
    {
        await Task.Delay(1000);

        // All asynchronous
        await Task.Delay(2000);
    }
}
