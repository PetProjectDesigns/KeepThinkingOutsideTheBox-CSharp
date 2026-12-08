// Chapter 05 - Example 14
// Section: Other Collection Types

namespace Chapter05.Example14;

internal class Program
{
    static void Main()
    {
        Stack<string> stack = new Stack<string>();

        // Adds an item
        stack.Push("Page 1");

        stack.Push("Page 2");

        // Removes and returns the last item
        Console.WriteLine(stack.Pop());
    }
}
