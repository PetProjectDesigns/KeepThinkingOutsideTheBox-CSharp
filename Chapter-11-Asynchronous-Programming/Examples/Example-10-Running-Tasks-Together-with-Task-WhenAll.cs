// Chapter 11 - Example 10
// Section: Running Tasks Together with Task.WhenAll
// Note: CountWordsAsync is not shown in the book at this point. A simple version is added so this runs.

namespace Chapter11.Example10;

internal class Program
{
    static async Task<int> CountWordsAsync(string path)
    {
        string text = await File.ReadAllTextAsync(path);
        return text.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    static async Task Main()
    {
        // Setup so this snippet can run on its own:
        File.WriteAllText("a.txt", "one two three");
        File.WriteAllText("b.txt", "four five");


        Task<int> a = CountWordsAsync("a.txt");
        Task<int> b = CountWordsAsync("b.txt");
        int[] counts = await Task.WhenAll(a, b);
        Console.WriteLine(counts[0] + counts[1]);
    }
}
