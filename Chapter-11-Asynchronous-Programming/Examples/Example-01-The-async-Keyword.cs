// Chapter 11 - Example 01
// Section: The async Keyword

namespace Chapter11.Example01;

internal class Program
{
    public static async Task FetchDataAsync()
    {
        Console.WriteLine("Fetching data...");
        await Task.Delay(2000); // Simulates an asynchronous task
        Console.WriteLine("Data fetched!");
    }

    static void Main()
    {
        // The methods above are called from your own code.
    }
}
