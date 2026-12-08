// Chapter 10 - Example 14
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example14;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            // Perform database operations
        }
    }
}
