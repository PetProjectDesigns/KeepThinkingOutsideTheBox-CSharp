// Chapter 11 - Example 23
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example23;

internal class Program
{
    static void Main()
    {
        // Task is started but not awaited
        Task task = Task.Delay(1000);

        Console.WriteLine("Task might not be completed yet.");
    }
}
