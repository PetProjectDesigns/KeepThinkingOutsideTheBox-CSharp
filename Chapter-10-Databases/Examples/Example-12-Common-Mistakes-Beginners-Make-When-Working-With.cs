// Chapter 10 - Example 12
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example12;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string userInput = "Alice";
        SqlConnection connection = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;");

        string query = "SELECT * FROM Students WHERE Name = @Name";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Name", userInput);
    }
}
