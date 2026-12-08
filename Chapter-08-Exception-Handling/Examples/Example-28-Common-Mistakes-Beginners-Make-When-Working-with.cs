// Chapter 08 - Example 28
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example28;

internal class Program
{
    static void Main()
    {
        // Too general
        throw new Exception("Invalid configuration.");
    }
}
