// Chapter 05 - Example 15
// Section: Other Collection Types

namespace Chapter05.Example15;

internal class Program
{
    static void Main()
    {
        HashSet<int> uniqueNumbers = new HashSet<int>();

        uniqueNumbers.Add(10);

        uniqueNumbers.Add(20);

        // Ignored because 10 is already in the set
        uniqueNumbers.Add(10);
    }
}
