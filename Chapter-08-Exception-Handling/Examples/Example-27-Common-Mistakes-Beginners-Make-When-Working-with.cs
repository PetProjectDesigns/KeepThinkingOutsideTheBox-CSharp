// Chapter 08 - Example 27
// Section: Common Mistakes Beginners Make When Working with Exceptions In C# programming

namespace Chapter08.Example27;

internal class Program
{
    static void Main()
    {
        try
        {
            string str = null;
            Console.WriteLine(str.Length);
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine("Object reference is null.");
        }
    }
}
