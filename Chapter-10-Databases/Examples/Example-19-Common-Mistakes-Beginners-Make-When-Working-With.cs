// Chapter 10 - Example 19
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example19;

internal class Program
{
    static void Main()
    {
        string query = "SELECT * FROM Students WHERE Grade = 'A'";
    }
}
