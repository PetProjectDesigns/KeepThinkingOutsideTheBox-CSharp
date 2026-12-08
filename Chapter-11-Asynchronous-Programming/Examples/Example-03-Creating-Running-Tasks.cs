// Chapter 11 - Example 03
// Section: Creating & Running Tasks

using System.Threading.Tasks;
using System;

namespace Chapter11.Example03;

class Program
{
    static async Task Main()
    {
        await RunTask();
    }

    static async Task RunTask()
    {
        Task<int> task = Task.Run(() =>
        {
            // Simulate a long computation
            Task.Delay(2000).Wait();

            // Return result
            return 42;
        });

        // Wait for the task to complete
        int result = await task;
        Console.WriteLine($"Result: {result}");
    }
}
