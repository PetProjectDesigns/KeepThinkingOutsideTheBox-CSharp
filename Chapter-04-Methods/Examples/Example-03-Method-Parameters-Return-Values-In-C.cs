// Chapter 04 - Example 03
// Section: Method Parameters & Return Values In C#

using System;

namespace Chapter04.Example03;

class Program {
    // Method that calculates the area
    static double CalculateArea(double length, double width) {
        // Returns the computed area
        return length * width;
    }

    static void Main() {
        Console.Write("Enter length: ");
        double length = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter width: ");
        double width = Convert.ToDouble(Console.ReadLine());

        // Calling the method
        double area = CalculateArea(length, width);
        Console.WriteLine("The area is: " + area);
    }
}
