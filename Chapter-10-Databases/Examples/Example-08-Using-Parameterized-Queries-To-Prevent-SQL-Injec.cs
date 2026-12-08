// Chapter 10 - Example 08
// Section: Using Parameterized Queries To Prevent SQL Injection
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example08;

class Program
{
    static void Main()
    {
        // Update with your actual SQL Server and database details
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        string query = "INSERT INTO Students (StudentID, Name, Age, Grade) VALUES (@StudentID, @Name, @Age, @Grade);";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                // Add parameter values
                command.Parameters.AddWithValue("@StudentID", 2);
                command.Parameters.AddWithValue("@Name", "Jane");
                command.Parameters.AddWithValue("@Age", 25);
                command.Parameters.AddWithValue("@Grade", "B");

                // Execute the command
                int rowsAffected = command.ExecuteNonQuery();

                Console.WriteLine(rowsAffected > 0
                    ? "Record inserted safely using parameterized query."
                    : "No records were inserted.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
