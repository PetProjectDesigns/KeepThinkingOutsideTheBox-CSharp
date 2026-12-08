// Chapter 11 - Example 12
// Section: Best Practices For Asynchronous Programming

namespace Chapter11.Example12;

internal class Program
{
    static void Main()
    {
        // Blocks the main thread
        Task.Delay(1000).Wait();
    }
}
