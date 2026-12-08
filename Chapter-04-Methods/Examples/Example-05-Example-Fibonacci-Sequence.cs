// Chapter 04 - Example 05
// Section: Example: Fibonacci Sequence

using System;

namespace Chapter04.Example05;

class Program {
    // Recursive method to calculate Fibonacci numbers
    static int Fibonacci(int n) {
        if (n <= 1) { // Base case: Fibonacci of 0 is 0, and Fibonacci of 1 is 1
            return n;
        } else {
            return Fibonacci(n - 1) + Fibonacci(n - 2); // Recursive calls
        }
    }

    static void Main() {
        int num = 6;
        Console.WriteLine("Fibonacci number at position " + num + " is " + Fibonacci(num));
    }
}

/* Output shown in the book:
Fibonacci number at position 6 is 8
*/
