// Chapter 10 - Example 04
// Section: CRUD Operations
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example04;

class Program
{
    static void Main()
    {
        // Define the connection string 
        // (Modify it to match your database)
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        // Define the SQL query
        string insertQuery = "INSERT INTO Students (StudentID, Name, Age, Grade) VALUES (1, 'John', 22, 'A');";

        // Establish the connection
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                // Open the connection
                connection.Open();

                // Create the command
                SqlCommand insertCommand = new SqlCommand(insertQuery, connection);

                // Execute the insert query
                int rowsAffected = insertCommand.ExecuteNonQuery();

                // Output success message
                Console.WriteLine(rowsAffected > 0 ? "Record inserted successfully." : "No records inserted.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        } // The connection is automatically closed 
        // at the end of the `using` block
    }
}
