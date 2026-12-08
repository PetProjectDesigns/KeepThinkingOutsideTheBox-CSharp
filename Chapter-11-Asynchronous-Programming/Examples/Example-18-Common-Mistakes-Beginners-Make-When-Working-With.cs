// Chapter 11 - Example 18
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example18;

internal class Program
{
    static async Task Main()
    {
        try
        {
            await Task.Run(() => throw new InvalidOperationException("Error"));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Caught exception: {ex.Message}");
        }
    }
}
