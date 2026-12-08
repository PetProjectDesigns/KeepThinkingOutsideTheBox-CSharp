// Chapter 10 - Example 07
// Section: Delete
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example07;

class Program
{
    static void Main()
    {
        // Replace with your actual server and database info
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        // Define the DELETE SQL command
        string deleteQuery = "DELETE FROM Students WHERE StudentID = 1;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            try
            {
                connection.Open();

                SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection);
                int rowsAffected = deleteCommand.ExecuteNonQuery();

                Console.WriteLine(rowsAffected > 0
                    ? "Record deleted successfully."
                    : "No matching records found to delete.");
            }
            catch (SqlException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
