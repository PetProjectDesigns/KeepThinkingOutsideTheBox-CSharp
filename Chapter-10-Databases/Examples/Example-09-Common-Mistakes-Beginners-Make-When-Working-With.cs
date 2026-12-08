// Chapter 10 - Example 09
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example09;

internal class Program
{
    static void Main()
    {
        string connectionString = "Data Source=ServerName;Initial Catalog=StudentDB;User ID=sa;Password=password;";
    }
}
