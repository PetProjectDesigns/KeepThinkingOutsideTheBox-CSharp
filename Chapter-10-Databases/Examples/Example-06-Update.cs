// Chapter 10 - Example 06
// Section: Update
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example06;

class Program
{
    static void Main()
    {
        // Update this with your actual server 
        // and database name
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        string updateQuery = "UPDATE Students SET Age = 23 WHERE StudentID = 1;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                int rowsAffected = updateCommand.ExecuteNonQuery();

                Console.WriteLine(rowsAffected > 0
                    ? "Record updated successfully."
                    : "No records were updated.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
