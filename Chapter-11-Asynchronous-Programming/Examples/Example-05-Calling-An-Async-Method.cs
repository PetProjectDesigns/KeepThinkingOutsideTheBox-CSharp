// Chapter 11 - Example 05
// Section: Calling An Async Method:

namespace Chapter11.Example05;

internal class Program
{
    public static async Task<string> GetGreetingAsync()
    {
        await Task.Delay(1000); // Simulate delay
        return "Hello, Asynchronous World!";
    }

    static async Task Main()
    {
        string greeting = await GetGreetingAsync();

        Console.WriteLine(greeting);
    }
}
