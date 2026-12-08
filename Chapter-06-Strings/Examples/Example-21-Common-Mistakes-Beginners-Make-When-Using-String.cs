// Chapter 06 - Example 21
// Section: Common Mistakes Beginners Make When Using Strings In C# Programming

namespace Chapter06.Example21;

internal class Program
{
    static void Main()
    {
        string name = "John";
        name.ToUpper(); // Mistake: The result is not stored, so `name` is still "John"
    }
}
