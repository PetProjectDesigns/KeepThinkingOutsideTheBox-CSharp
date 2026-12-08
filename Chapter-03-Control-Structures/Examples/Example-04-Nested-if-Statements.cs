// Chapter 03 - Example 04
// Section: Nested if Statements

using System;

namespace Chapter03.Example04;

class Program
{
    static void Main()
    {
        Console.Write("Enter your score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        if (score >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (score >= 75)
        {
            Console.WriteLine("Grade: B");
        }
        else
        {
            Console.WriteLine("Grade: C");
        }
    }
}
