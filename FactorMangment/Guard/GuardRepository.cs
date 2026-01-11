using FactorMangment.Common;
using System.Data;
using System.Data.SqlClient;

namespace FactorMangment.Guard
{
    public class GuardRepository
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "SELECT GuardID, GuardName, Phone, Shift FROM Guard ORDER BY GuardName";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
