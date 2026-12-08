// Chapter 10 - Example 02
// Section: Establish A Connection

using System.Data.SqlClient;

namespace Chapter10.Example02;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        Console.WriteLine("Connection established successfully!");

        connection.Close();
    }
}
