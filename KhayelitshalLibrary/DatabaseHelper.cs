using Microsoft.Data.SqlClient;

namespace KhayelitshalLibrary
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            "Server=VICTUS;Database=KhayelitshaLibraryDB;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to connect to the library database.\n\n" +
                    "Please make sure SQL Server is running and the database is available.\n\n" +
                    "Error: " + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }
    }
}