// Chapter 10 - Example 10
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming
// Note: Reads DefaultConnection from App.config (included in this project).

using System.Configuration;
using System.Data.SqlClient;

namespace Chapter10.Example10;

internal class Program
{
    static void Main()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
    }
}
