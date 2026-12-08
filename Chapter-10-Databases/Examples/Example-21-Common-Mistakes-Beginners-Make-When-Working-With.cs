// Chapter 10 - Example 21
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming
// Note: The book abbreviates the SQL with '...'. Real statements are used so this runs: the INSERT works, the second
// Note: command fails (there is no such table), and the INSERT is left behind. That is the book's point.
// Note: This example is meant to fail. It shows a common mistake and ends with SqlException.
// Note: The menu reports the error and carries on.

using System.Data.SqlClient;

namespace Chapter10.Example21;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlCommand command1 = new SqlCommand("INSERT INTO Students (StudentID, Name, Age, Grade) VALUES (ABS(CHECKSUM(NEWID())) % 1000000 + 1000, 'Temp', 20, 'B')", connection);
            command1.ExecuteNonQuery();

            SqlCommand command2 = new SqlCommand("UPDATE NoSuchTable SET X = 1", connection);

            // Fails, leaving partial changes
            command2.ExecuteNonQuery();
        }
    }
}
