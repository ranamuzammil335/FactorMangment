using System;
using System.Data;
using System.Data.SqlClient;
using FactorMangment.Common;

namespace FactorMangment.Vehicle
{
    public class VehicleRepository
    {
        public bool Add(VehicleModel vehicle)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "INSERT INTO Vehicle (VehicleNumber, VehicleType) VALUES (@number, @type)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@number", vehicle.VehicleNumber);
                cmd.Parameters.AddWithValue("@type", vehicle.VehicleType);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(VehicleModel vehicle)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "UPDATE Vehicle SET VehicleNumber = @number, VehicleType = @type WHERE VehicleID = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", vehicle.VehicleID);
                cmd.Parameters.AddWithValue("@number", vehicle.VehicleNumber);
                cmd.Parameters.AddWithValue("@type", vehicle.VehicleType);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "SELECT VehicleID, VehicleNumber, VehicleType FROM Vehicle ORDER BY VehicleNumber";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public bool Delete(int vehicleId)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                
                string checkSql = "SELECT COUNT(*) FROM Entry WHERE VehicleID = @id";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@id", vehicleId);
                int count = (int)checkCmd.ExecuteScalar();
                
                if (count > 0)
                    throw new Exception("Cannot delete - vehicle has entry records");
                
                string sql = "DELETE FROM Vehicle WHERE VehicleID = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", vehicleId);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
