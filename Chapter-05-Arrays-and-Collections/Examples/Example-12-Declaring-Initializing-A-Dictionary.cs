// Chapter 05 - Example 12
// Section: Declaring & Initializing A Dictionary:

using System.Collections.Generic;
using System;

namespace Chapter05.Example12;

class Program {
    static void Main() {
        // Declaring and initializing a dictionary 
        // with string keys and int values
        Dictionary<string, int> phoneBook = new Dictionary<string, int>() {
            { "Alice", 5551234 },
            { "Bob", 5555678 }
        };

        // Adding a new key-value pair using the Add method
        phoneBook.Add("Charlie", 5559876);

        // Alternatively, adding or 
        // updating values using the indexer syntax
        phoneBook["Diana"] = 5554321;

        // Accessing a value using its unique key
        Console.WriteLine("Alice's number: " + phoneBook["Alice"]); // Outputs: 5551234

        // Checking if a key exists before 
        // looking it up to avoid runtime exceptions
        if (phoneBook.ContainsKey("Bob")) {
            Console.WriteLine("Bob's number is registered.");
        }
    }
}
