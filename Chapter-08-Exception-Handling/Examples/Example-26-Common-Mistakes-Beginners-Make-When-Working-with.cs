// Chapter 08 - Example 26
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example26;

internal class Program
{
    static void Main()
    {
        try
        {
            string str = null;

            // NullReferenceException
            Console.WriteLine(str.Length);
        }
        catch
        {
            // Too generic
            Console.WriteLine("An error occurred.");
        }
    }
}
