// Chapter 10 - Example 22
// Section: Common Mistakes Beginners Make When Working With Databases (SQL) In C# Programming
// Note: The book abbreviates the SQL with '...'. Real statements are used so this runs: the second command fails and the
// Note: transaction rolls the INSERT back, so nothing is left behind.

using System.Data.SqlClient;

namespace Chapter10.Example22;

internal class Program
{
    static void Main()
    {
        // Setup so this snippet can run on its own:
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Trusted_Connection=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                SqlCommand command1 = new SqlCommand("INSERT INTO Students (StudentID, Name, Age, Grade) VALUES (ABS(CHECKSUM(NEWID())) % 1000000 + 1000, 'Temp', 20, 'B')", connection, transaction);
                command1.ExecuteNonQuery();

                SqlCommand command2 = new SqlCommand("UPDATE NoSuchTable SET X = 1", connection, transaction);
                command2.ExecuteNonQuery();

                // Commit changes if all operations succeed
                transaction.Commit();
            }
            catch
            {
                // Rollback changes if any operation fails
                transaction.Rollback();
            }
        }
    }
}
