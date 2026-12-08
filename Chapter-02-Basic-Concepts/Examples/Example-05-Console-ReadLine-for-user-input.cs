// Chapter 02 - Example 05
// Section: Console.ReadLine() for user input

using System;

namespace Chapter02.Example05;

class Program
{
    static void Main()
    {
        // Declare a variable to store the user's age
        int age;

        // Prompt the user for input
        Console.WriteLine("Enter your age: ");
        // Note: Write() keeps the cursor on the same line

        // Take user input and store it in the age variable
        age = Convert.ToInt32(Console.ReadLine()); // Convert the input from string to an integer

        // Output the entered age
        Console.WriteLine("You are " + age + " years old.");
    }
}
