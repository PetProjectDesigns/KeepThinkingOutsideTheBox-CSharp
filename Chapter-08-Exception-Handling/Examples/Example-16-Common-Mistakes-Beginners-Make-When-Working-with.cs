// Chapter 08 - Example 16
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example16;

internal class Program
{
    static void Main()
    {
        // No details provided
        throw new Exception();
    }
}
