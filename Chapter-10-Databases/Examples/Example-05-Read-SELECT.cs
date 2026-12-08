// Chapter 10 - Example 05
// Section: Read (SELECT)
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example05;

class Program
{
    static void Main()
    {
        // Define the connection string 
        // (Modify this with your actual database details)
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        // Define the SQL query
        string selectQuery = "SELECT * FROM Students";

        // Establish connection
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                // Open the connection
                connection.Open();

                SqlCommand selectCommand = new SqlCommand(selectQuery, connection);
                SqlDataReader reader = selectCommand.ExecuteReader();

                // Read and display each row
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["StudentID"]}, Name: {reader["Name"]}, Age: {reader["Age"]}, Grade: {reader["Grade"]}");
                }

                // Close the reader after use
                reader.Close();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
        // Connection is automatically closed
        // at the end of the `using` block
    }
}
