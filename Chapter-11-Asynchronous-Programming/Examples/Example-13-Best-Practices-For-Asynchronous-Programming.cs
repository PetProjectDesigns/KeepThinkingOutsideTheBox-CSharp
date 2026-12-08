// Chapter 11 - Example 13
// Section: Best Practices For Asynchronous Programming

namespace Chapter11.Example13;

internal class Program
{
    static async Task Main()
    {
        // Non-blocking
        await Task.Delay(1000);
    }
}
