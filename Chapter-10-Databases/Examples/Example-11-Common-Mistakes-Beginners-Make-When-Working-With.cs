// Chapter 10 - Example 11
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming
// Note: This is the UNSAFE version (SQL built by joining strings). It only builds the command; it does not run it.

using System.Data.SqlClient;

namespace Chapter10.Example11;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string userInput = "Alice";
        SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;");

        string query = "SELECT * FROM Students WHERE Name = '" + userInput + "'";

        SqlCommand command = new SqlCommand(query, connection);
    }
}
