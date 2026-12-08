// Chapter 06 - Example 18
// Section: Real-Life Example: User Input and Array Storage

using System;

namespace Chapter06.Example18;

class Program
{
    static void Main()
    {
        // Define an array to store tasks
        string[] tasks = new string[3];

        // Collect user input for tasks
        for (int i = 0; i < tasks.Length; i++)
        {
            Console.Write($"Enter task {i + 1}: ");
            tasks[i] = Console.ReadLine();
        }

        // Display the collected tasks
        Console.WriteLine("\nYour tasks are:");
        foreach (string task in tasks)
        {
            Console.WriteLine($"- {task}");
        }
    }
}

/* Output shown in the book:
Enter task 1: Buy groceries
Enter task 2: Finish project
Enter task 3: Call mom

Your tasks are:
- Buy groceries
- Finish project
- Call mom
*/
