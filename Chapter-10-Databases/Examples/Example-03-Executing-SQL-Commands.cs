// Chapter 10 - Example 03
// Section: Executing SQL Commands
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;
using System;

namespace Chapter10.Example03;

class Program
{
    static void Main()
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = "SELECT * FROM Students";
            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["StudentID"]}, Name: {reader["Name"]}, Age: {reader["Age"]}, Grade: {reader["Grade"]}");
            }
        }
    }
}
