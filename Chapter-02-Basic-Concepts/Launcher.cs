// Menu that runs any example in this chapter.
//   dotnet run                 shows the menu
//   dotnet run -- 07           runs Example 07 straight away
// In Visual Studio: press F5 (or Ctrl+F5) and type a number.
using System.Reflection;
using System.Text;

namespace Chapter02;

internal static class Launcher
{
    private record Entry(string Number, string Title, string Namespace, bool Runnable);

    private static readonly Entry[] Examples =
    {
        new("01", "Basic Syntax & Structure", "Chapter02.Example01", true),
        new("02", "Variables", "Chapter02.Example02", true),
        new("03", "Nullable Types", "Chapter02.Example03", true),
        new("04", "Console.WriteLine() for Output", "Chapter02.Example04", true),
        new("05", "Console.ReadLine() for user input", "Chapter02.Example05", true),
        new("06", "Console.ReadLine() for user input", "Chapter02.Example06", true),
        new("07", "Formatting Output", "Chapter02.Example07", true),
        new("08", "Arithmetic Operators", "Chapter02.Example08", true),
        new("09", "Relational & Logical Operators", "Chapter02.Example09", true),
        new("10", "Logical Operators", "Chapter02.Example10", true),
        new("11", "Assignment Operators", "Chapter02.Example11", true),
        new("12", "Common Mistakes in C# programming", "Chapter02.Example12", true),
        new("13", "Common Mistakes in C# programming", "Chapter02.Example13", true),
        new("14", "Common Mistakes in C# programming", "Chapter02.Example14", true),
        new("15", "Common Mistakes in C# programming", "Chapter02.Example15", true),
        new("16", "Common Mistakes in C# programming", "Chapter02.Example16", true),
        new("17", "Common Mistakes in C# programming", "Chapter02.Example17", true),
        new("18", "Common Mistakes in C# programming", "Chapter02.Example18", true),
        new("19", "Common Mistakes in C# programming", "Chapter02.Example19", true),
        new("20", "Common Mistakes in C# programming", "Chapter02.Example20", true),
        new("21", "09. Forgetting Braces {} in Conditional Statements", "Chapter02.Example21", true),
        new("22", "09. Forgetting Braces {} in Conditional Statements", "Chapter02.Example22", true),
        new("23", "09. Forgetting Braces {} in Conditional Statements", "Chapter02.Example23", true),
        new("24", "09. Forgetting Braces {} in Conditional Statements", "Chapter02.Example24", true)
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
            Console.WriteLine("Chapter 02 examples (type a number, or Q to quit)");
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
