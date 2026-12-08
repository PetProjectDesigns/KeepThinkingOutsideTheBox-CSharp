// Chapter 11 - Example 04
// Section: Handling Task Exceptions

namespace Chapter11.Example04;

internal class Program
{
    static async Task Main()
    {
        try
        {
            Task task = Task.Run(() =>
            {
                throw new InvalidOperationException("Something went wrong.");
            });

            // Wait for the task to complete
            await task;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
