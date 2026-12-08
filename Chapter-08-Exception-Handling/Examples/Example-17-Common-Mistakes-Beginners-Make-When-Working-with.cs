// Chapter 08 - Example 17
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example17;

internal class Program
{
    static void Main()
    {
        throw new Exception("Input value cannot be null.");
    }
}
