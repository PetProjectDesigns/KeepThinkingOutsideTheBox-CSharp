// Chapter 08 - Example 24
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example24;

internal class Program
{
    static void Main()
    {
        try
        {
            int number = int.Parse("abc");
        }
        catch (Exception)
        {
            // Original exception lost
            throw new Exception("Error processing input.");
        }
    }
}
