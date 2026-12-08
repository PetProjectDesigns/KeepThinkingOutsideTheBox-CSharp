// Chapter 05 - Example 13
// Section: Other Collection Types

namespace Chapter05.Example13;

internal class Program
{
    static void Main()
    {
        Queue<string> queue = new Queue<string>();

        // Adds an item to the back of the line
        queue.Enqueue("Task 1");

        queue.Enqueue("Task 2");

        // Removes and returns the first item
        Console.WriteLine(queue.Dequeue());
    }
}
