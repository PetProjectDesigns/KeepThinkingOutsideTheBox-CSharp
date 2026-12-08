// Chapter 11 - Example 02
// Section: The await Keyword

namespace Chapter11.Example02;

internal class Program
{
    static async Task Main()
    {
        // Waits 1 second asynchronously
        await Task.Delay(1000);
    }
}
