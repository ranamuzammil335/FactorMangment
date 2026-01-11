using FactorMangment.Common;
using System.Data;
using System.Data.SqlClient;

namespace FactorMangment.Gate
{
    public class GateRepository
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "SELECT GateID, GateName, Location FROM Gate ORDER BY GateName";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
