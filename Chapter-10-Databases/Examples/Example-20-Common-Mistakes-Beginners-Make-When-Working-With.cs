// Chapter 10 - Example 20
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example20;

internal class Program
{
    const string TableName = "Students";

    static void Main()
    {

        string query = $"SELECT * FROM {TableName} WHERE Grade = @Grade";
    }
}
