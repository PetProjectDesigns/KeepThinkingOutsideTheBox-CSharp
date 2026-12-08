// Chapter 08 - Example 09
// Section: Preserving The Original Error

using System;

namespace Chapter08.Example09;

class Program
{
    static void LoadSettings()
    {
        try
        {
            int[] values = { 1, 2, 3 };
            Console.WriteLine(values[9]);
        }
        catch (IndexOutOfRangeException ex)
        {
            // Report it meaningfully, however 
            // carry the cause along
            throw new InvalidOperationException("Could not load settings.", ex);
        }
    }

    static void Main()
    {
        try
        {
            LoadSettings();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("What failed: " + ex.Message);
            Console.WriteLine("Why:         " + ex.InnerException.Message);
        }
    }
}

/* Output shown in the book:
What failed: Could not load settings.
Why:         Index was outside the bounds of the array.
*/
