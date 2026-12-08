// Chapter 02 - Example 06
// Section: Console.ReadLine() for user input

using System;

namespace Chapter02.Example06;

class Program
{
    static void Main()
    {
        int length, width; // Declare variables

        // Prompt the user for input
        Console.WriteLine("Enter length: ");

        // Read and convert input to an integer
        length = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter width: ");

        // Read and convert input to an integer
        width = Convert.ToInt32(Console.ReadLine());

        // Calculate the area
        int area = length * width;

        // Output the result
        Console.WriteLine("The area of the rectangle is: " + area);
    }
}
