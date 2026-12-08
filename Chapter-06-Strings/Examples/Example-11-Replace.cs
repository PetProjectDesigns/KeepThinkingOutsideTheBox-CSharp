// Chapter 06 - Example 11
// Section: Replace

using System;

namespace Chapter06.Example11;

class Program
{
    static void Main()
    {
        string sentence = "I like apples.";

        // Replace "apples" with "bananas"
        string updatedSentence = sentence.Replace("apples", "bananas");

        // Output the updated sentence
        Console.WriteLine("Original sentence: " + sentence);
        Console.WriteLine("Updated sentence: " + updatedSentence);
    }
}

/* Output shown in the book:
Original sentence: I like apples.
Updated sentence: I like bananas.
*/
