// Chapter 11 - Example 28
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example28;

internal class Program
{
    static async Task Main()
    {
        await Task.Delay(1000).ConfigureAwait(false);
    }
}
