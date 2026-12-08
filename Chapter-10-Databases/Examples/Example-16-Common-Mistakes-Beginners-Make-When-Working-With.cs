// Chapter 10 - Example 16
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming

using System.Data.SqlClient;

namespace Chapter10.Example16;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";
        string query = "UPDATE Students SET Age = Age WHERE StudentID = 1";

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Database error: " + ex.Message);
        }
    }
}
