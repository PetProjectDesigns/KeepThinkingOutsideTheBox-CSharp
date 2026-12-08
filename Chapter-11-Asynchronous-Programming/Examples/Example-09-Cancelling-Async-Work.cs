// Chapter 11 - Example 09
// Section: Cancelling Async Work

namespace Chapter11.Example09;

internal class Program
{
 
    static async Task DownloadAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"Chunk {i + 1} done");
        }
    }

    static async Task Main()
    {
        using var cts = new CancellationTokenSource(
            TimeSpan.FromSeconds(2));
        try
        {
            await DownloadAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cancelled.");
        }
    }
}
