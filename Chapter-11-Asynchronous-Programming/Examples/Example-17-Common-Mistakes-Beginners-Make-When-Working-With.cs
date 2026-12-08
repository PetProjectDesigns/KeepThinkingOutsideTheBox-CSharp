// Chapter 11 - Example 17
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example17;

internal class Program
{
    static void Main()
    {
        // No exception handling
        Task.Run(() => throw new InvalidOperationException("Error"));
    }
}
