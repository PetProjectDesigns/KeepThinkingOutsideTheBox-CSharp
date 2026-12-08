// Chapter 04 - Example 01
// Section: Basic Syntax For Declaring A Function

using System;

namespace Chapter04.Example01;

class Program {
    // Method declaration and definition
    static int Add(int a, int b) {
        return a + b;
    }

    static void Main() {
        int result = Add(5, 10); // Method call
        Console.WriteLine("The sum is: " + result);
    }
}
