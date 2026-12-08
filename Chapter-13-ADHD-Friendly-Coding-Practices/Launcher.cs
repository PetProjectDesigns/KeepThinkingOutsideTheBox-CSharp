// Menu that runs any example in this chapter.
//   dotnet run                 shows the menu
//   dotnet run -- 07           runs Example 07 straight away
// In Visual Studio: press F5 (or Ctrl+F5) and type a number.
using System.Reflection;
using System.Text;

namespace Chapter13;

internal static class Launcher
{
    private record Entry(string Number, string Title, string Namespace, bool Runnable);

    private static readonly Entry[] Examples =
    {
        new("01", "Code Readability: Make Your Code Talk to You", "Chapter13.Example01", true),
        new("02", "Code Readability: Make Your Code Talk to You", "Chapter13.Example02", true),
        new("03", "Organizing Code Into Methods & Classes", "Chapter13.Example03", true),
        new("04", "Organizing Code Into Methods & Classes", "Chapter13.Example04", true),
        new("05", "Common Debugging Practices", "Chapter13.Example05", true),
        new("06", "Keeping & Managing Code Snippets", "Chapter13.Example06", true),
        new("07", "Work On Passion Projects", "Chapter13.Example07", true)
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
            Console.WriteLine("Chapter 13 examples (type a number, or Q to quit)");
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
