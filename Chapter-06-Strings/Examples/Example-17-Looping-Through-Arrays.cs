// Chapter 06 - Example 17
// Section: Looping Through Arrays

using System;

namespace Chapter06.Example17;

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
