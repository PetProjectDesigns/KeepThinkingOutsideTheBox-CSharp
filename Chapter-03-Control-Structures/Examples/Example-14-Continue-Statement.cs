// Chapter 03 - Example 14
// Section: Continue Statement

using System;

namespace Chapter03.Example14;

class Program
{
    static void Main()
    {
        // Array of grades
        int[] grades = {85, 92, 78, 65, 88};

        for (int i = 0; i < grades.Length; i++)
        {
            if (grades[i] < 70)
            {
                Console.WriteLine($"Grade {grades[i]}: Fail");
                // Skip the rest of the loop for this iteration
                continue;
            }
            Console.WriteLine($"Grade {grades[i]}: Pass");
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
