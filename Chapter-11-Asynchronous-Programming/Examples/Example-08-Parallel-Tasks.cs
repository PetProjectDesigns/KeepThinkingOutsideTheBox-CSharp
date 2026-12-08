// Chapter 11 - Example 08
// Section: Parallel Tasks:

using System.Threading.Tasks;
using System;

namespace Chapter11.Example08;

class Program
{
    static async Task Main()
    {
        // Simulate Task 1
        Task task1 = Task.Delay(2000); 

        // Simulate Task 2
        Task task2 = Task.Delay(3000); 

        Console.WriteLine("Tasks started...");

        // Wait for both tasks to finish
        await Task.WhenAll(task1, task2);
        Console.WriteLine("All tasks completed.");
    }
}
