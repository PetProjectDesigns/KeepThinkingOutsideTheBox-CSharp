// Chapter 08 - Example 25
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming
// Note: This example is meant to fail. It shows a common mistake and ends with Exception.
// Note: The menu reports the error and carries on.

namespace Chapter08.Example25;

internal class Program
{
    static void Main()
    {
        try
        {
            int number = int.Parse("abc");
        }
        catch (Exception ex)
        {
            throw new Exception("Error processing input.", ex);
        }
    }
}
