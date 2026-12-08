// Chapter 02 - Example 07
// Section: Formatting Output

using System;

namespace Chapter02.Example07;

class Program
{
    static void Main()
    {
        // \n - Newline is automatic in WriteLine()
        Console.WriteLine("Escape Sequences in C#:");

        // \t - Tab
        Console.WriteLine("Hello\tWorld!");

        // \b - Backspace (may not work in all consoles)
        Console.WriteLine("Backspace test: ABC\bD");

        // \r - Overwrites "Hello"
        Console.WriteLine("Carriage return test: Hello\rWORLD!");

        // \a - Alarm sound
        // (may not work in some environments)
        Console.WriteLine("This will make a sound: \a");

        // \f - Form feed (rarely visible in console apps)
        Console.WriteLine("Form feed:\fNext Page");

        // \v - Vertical tab
        // (effect depends on the environment)
        Console.WriteLine("Vertical Tab:\vSpacing Effect");

        // \\ - Print a literal backslash
        Console.WriteLine("Backslash: \\");

        // \' - Print a single quote
        Console.WriteLine("Single quote: \'");

        // \" - Print double quotes
        Console.WriteLine("Double quote: \"Hello!\"");

        // \0 - Null character
        // (marks end of string)
        // (doesn't display anything)
        Console.WriteLine("Null character test:\0(This won't be visible)");
    }
}
