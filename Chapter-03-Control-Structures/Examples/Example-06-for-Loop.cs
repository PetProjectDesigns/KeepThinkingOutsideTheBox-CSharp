// Chapter 03 - Example 06
// Section: for Loop

using System;

namespace Chapter03.Example06;

class Program
{
    static void Main()
    {
        // Array of grades
        int[] grades = {85, 92, 78, 65, 88};

        foreach (int grade in grades)
        {
            if (grade >= 70)
            {
                Console.WriteLine($"Grade {grade}: Pass");
            }
            else
            {
                Console.WriteLine($"Grade {grade}: Fail");
            }
        }
    }
}

/* Output shown in the book:
Grade 85: Pass
Grade 92: Pass
Grade 78: Pass
Grade 65: Fail
Grade 88: Pass
*/
