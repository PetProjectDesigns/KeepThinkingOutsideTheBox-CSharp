// Chapter 09 - Example 21
// Section: Common Mistakes Beginners Make When Working With File Handling In C# Programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter09.Example21;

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
