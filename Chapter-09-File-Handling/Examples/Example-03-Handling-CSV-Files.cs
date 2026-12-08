// Chapter 09 - Example 03
// Section: Handling CSV Files

using System.IO;
using System;

namespace Chapter09.Example03;

class Program
{
    static void Main()
    {
        string filePath = "data.csv";

        try
        {
        using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Write the headings
                writer.WriteLine("Name,Age,City");

                // Write some lines of csv data
                writer.WriteLine("John,30,New York");
                writer.WriteLine("Jane,25,London");
            }

            // Let the user know the csv was created.
            Console.WriteLine("CSV file created successfully.");
        }
        catch (IOException ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}
