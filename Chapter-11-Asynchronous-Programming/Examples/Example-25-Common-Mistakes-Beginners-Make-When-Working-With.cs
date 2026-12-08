// Chapter 11 - Example 25
// Section: Common Mistakes Beginners Make When Working With Asynchronous Programming In C#

namespace Chapter11.Example25;

internal class Program
{
    static async void MyMethod()
    {
        await Task.Delay(1000);

        // Exception is not catchable
        throw new Exception("Error");
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
