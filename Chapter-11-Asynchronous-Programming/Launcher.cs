// Menu that runs any example in this chapter.
//   dotnet run                 shows the menu
//   dotnet run -- 07           runs Example 07 straight away
// In Visual Studio: press F5 (or Ctrl+F5) and type a number.
using System.Reflection;
using System.Text;

namespace Chapter11;

internal static class Launcher
{
    private record Entry(string Number, string Title, string Namespace, bool Runnable);

    private static readonly Entry[] Examples =
    {
        new("01", "The async Keyword", "Chapter11.Example01", true),
        new("02", "The await Keyword", "Chapter11.Example02", true),
        new("03", "Creating & Running Tasks", "Chapter11.Example03", true),
        new("04", "Handling Task Exceptions", "Chapter11.Example04", true),
        new("05", "Calling An Async Method:", "Chapter11.Example05", true),
        new("06", "Working with async and await in Real-World Scenarios", "Chapter11.Example06", true),
        new("07", "Asynchronous File I/O:", "Chapter11.Example07", true),
        new("08", "Parallel Tasks:", "Chapter11.Example08", true),
        new("09", "Cancelling Async Work", "Chapter11.Example09", true),
        new("10", "Running Tasks Together with Task.WhenAll", "Chapter11.Example10", true),
        new("11", "Streams of Results with IAsyncEnumerable", "Chapter11.Example11", true),
        new("12", "Best Practices For Asynchronous Programming", "Chapter11.Example12", true),
        new("13", "Best Practices For Asynchronous Programming", "Chapter11.Example13", true),
        new("14", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example14", true),
        new("15", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example15", true),
        new("16", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example16", true),
        new("17", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example17", true),
        new("18", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example18", true),
        new("19", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example19", true),
        new("20", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example20", true),
        new("21", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example21", true),
        new("22", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example22", true),
        new("23", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example23", true),
        new("24", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example24", true),
        new("25", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example25", true),
        new("26", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example26", true),
        new("27", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example27", true),
        new("28", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example28", true),
        new("29", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example29", true),
        new("30", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example30", true),
        new("31", "Common Mistakes Beginners Make When Working With Asynchronous Programming In C#", "Chapter11.Example31", true)
    };

    private static int Main(string[] args)
    {
        if (args.Length > 0)
        {
            Entry chosen = Array.Find(Examples, e => e.Number == args[0].PadLeft(2, '0'));
            if (chosen == null) { Console.WriteLine("No example numbered " + args[0]); return 2; }
            return Run(chosen);
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Chapter 11 examples (type a number, or Q to quit)");
            Console.WriteLine("-----------------------------------------------------");
            foreach (Entry e in Examples)
                Console.WriteLine($"  {e.Number}  {e.Title}{(e.Runnable ? "" : "   (definitions only)")}");
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == null || line.Trim().ToUpper() == "Q") return 0;
            Entry pick = Array.Find(Examples, e => e.Number == line.Trim().PadLeft(2, '0'));
            if (pick == null) { Console.WriteLine("Not a number on the list."); continue; }
            Run(pick);
        }
    }

    private static int Run(Entry e)
    {
        Console.WriteLine();
        Console.WriteLine($"=== Example {e.Number}: {e.Title} ===");
        MethodInfo main = null;
        foreach (Type t in typeof(Launcher).Assembly.GetTypes())
        {
            if (t.Namespace != e.Namespace) continue;
            main = t.GetMethod("Main", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (main != null) break;
        }
        if (main == null)
        {
            Console.WriteLine("This example only defines types. Read the code in the Examples folder and use it in your own program.");
            return 0;
        }

        TextWriter original = Console.Out;
        CountingWriter counter = new CountingWriter(original);
        Console.SetOut(counter);
        int exitCode = 0;
        try
        {
            object[] parameters = main.GetParameters().Length == 0 ? null : new object[] { new string[0] };
            object result = main.Invoke(null, parameters);
            if (result is Task task) task.GetAwaiter().GetResult();
        }
        catch (TargetInvocationException ex)
        {
            Exception inner = ex.InnerException ?? ex;
            Console.WriteLine();
            Console.WriteLine($"[The example ended with an unhandled {inner.GetType().Name}: {inner.Message}]");
            exitCode = 1;
        }
        finally
        {
            Console.SetOut(original);
        }
        if (counter.Count == 0)
            Console.WriteLine("(This snippet ran but does not print anything. Open its file in the Examples folder and read the code.)");
        return exitCode;
    }

    // Counts what an example writes, so we can tell when it printed nothing.
    private sealed class CountingWriter : TextWriter
    {
        private readonly TextWriter inner;
        public int Count { get; private set; }
        public CountingWriter(TextWriter inner) { this.inner = inner; }
        public override Encoding Encoding => inner.Encoding;
        public override void Write(char value) { Count++; inner.Write(value); }
        public override void Write(string value) { Count += value?.Length ?? 0; inner.Write(value); }
        public override void Write(char[] buffer, int index, int count) { Count += count; inner.Write(buffer, index, count); }
        public override void Flush() { inner.Flush(); }
    }
}
