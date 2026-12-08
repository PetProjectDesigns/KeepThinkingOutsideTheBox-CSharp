// Chapter 04 - Example 04
// Section: Understanding Recursion

using System;

namespace Chapter04.Example04;

class Program {
    // Recursive method to calculate factorial
    static int Factorial(int n) {
        if (n <= 1) { // Base case: factorial of 0 or 1 is 1
            return 1;
        } else {
            return n * Factorial(n - 1); // Recursive call
        }
    }

    static void Main() {
        int num = 5;
        Console.WriteLine("Factorial of " + num + " is " + Factorial(num));
    }
}
