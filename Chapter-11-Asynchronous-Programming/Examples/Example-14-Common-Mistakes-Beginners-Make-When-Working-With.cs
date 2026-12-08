// Chapter 11 - Example 14
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example14;

internal class Program
{
    static void Main()
    {
        Task.Delay(1000).Wait(); // Blocks the thread

        // Blocks the thread
        string result = Task.Run(() => "Hello").Result;
    }
}
