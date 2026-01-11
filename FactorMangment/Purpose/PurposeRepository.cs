using FactorMangment.Common;
using System.Data;
using System.Data.SqlClient;

namespace FactorMangment.Purpose
{
    public class PurposeRepository
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "SELECT PurposeID, PurposeName FROM Purpose ORDER BY PurposeName";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public int GetOrCreate(string purposeName)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                
                string checkSql = "SELECT PurposeID FROM Purpose WHERE PurposeName = @name";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@name", purposeName);
                object result = checkCmd.ExecuteScalar();
                
                if (result != null)
                    return (int)result;
                
                string insertSql = "INSERT INTO Purpose (PurposeName) OUTPUT INSERTED.PurposeID VALUES (@name)";
                SqlCommand insertCmd = new SqlCommand(insertSql, conn);
                insertCmd.Parameters.AddWithValue("@name", purposeName);
                return (int)insertCmd.ExecuteScalar();
            }
        }
    }
}
