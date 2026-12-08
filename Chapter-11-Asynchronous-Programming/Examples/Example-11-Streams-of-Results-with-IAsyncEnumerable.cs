// Chapter 11 - Example 11
// Section: Streams of Results with IAsyncEnumerable

namespace Chapter11.Example11;

internal class Program
{
    static async IAsyncEnumerable<int> CountAsync(int max)
    {
        for (int i = 1; i <= max; i++)
        {
            await Task.Delay(300);
            yield return i;
        }
    }

    static async Task Main()
    {
 
        await foreach (int n in CountAsync(3))
        {
            Console.WriteLine(n);
        }
    }
}
