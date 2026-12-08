// Chapter 10 - Example 13
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming
// Note: This is the version that never closes the connection. Shown on purpose; compare with the next example.

using System.Data.SqlClient;

namespace Chapter10.Example13;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        // Connection is never closed
    }
}
