// Chapter 10 - Example 01
// Section: Connection String
// Note: The book uses a placeholder server name. This version points at SQL Server LocalDB, which
// Note: comes with Visual Studio. Run Sql\00-Setup.sql once first. Change the connection string
// Note: if you use a different SQL Server.

using System.Data.SqlClient;

namespace Chapter10.Example01;

internal class Program
{
    static void Main()
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";
    }
}
