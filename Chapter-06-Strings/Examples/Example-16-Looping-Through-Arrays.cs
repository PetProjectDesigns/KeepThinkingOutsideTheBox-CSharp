// Chapter 06 - Example 16
// Section: Looping Through Arrays

using System;

namespace Chapter06.Example16;

class Program
{
    static void Main()
    {
        string[] fruits = { "Apple", "Banana", "Cherry" };

        for (int i = 0; i < fruits.Length; i++)
        {
            Console.WriteLine("Fruit: " + fruits[i]);
        }
    }
}
