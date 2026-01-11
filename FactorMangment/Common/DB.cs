using System.Data.SqlClient;

namespace FactorMangment.Common
{
    public class DB
    {
        private static string connectionString = "Server=localhost;Database=GateDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
