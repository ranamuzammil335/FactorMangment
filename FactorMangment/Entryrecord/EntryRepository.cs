using FactorMangment.Common;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FactorMangment.Entryrecord
{
    public class EntryRepository
    {
        public bool Add(EntryModel entry)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = @"INSERT INTO Entry (PersonID, VehicleID, GateID, GuardID, PurposeID, EntryTime) 
                               VALUES (@personId, @vehicleId, @gateId, @guardId, @purposeId, GETDATE())";
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@personId", entry.PersonID);
                cmd.Parameters.AddWithValue("@vehicleId", entry.VehicleID.HasValue ? (object)entry.VehicleID.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@gateId", entry.GateID);
                cmd.Parameters.AddWithValue("@guardId", entry.GuardID);
                cmd.Parameters.AddWithValue("@purposeId", entry.PurposeID);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool MarkExit(int entryId)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "UPDATE Entry SET ExitTime = GETDATE() WHERE EntryID = @id AND ExitTime IS NULL";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", entryId);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = @"SELECT e.EntryID, p.Name AS PersonName, v.VehicleNumber, g.GateName, 
                               gu.GuardName, pu.PurposeName AS Purpose, e.EntryTime, e.ExitTime
                               FROM Entry e
                               INNER JOIN Person p ON e.PersonID = p.PersonID
                               LEFT JOIN Vehicle v ON e.VehicleID = v.VehicleID
                               INNER JOIN Gate g ON e.GateID = g.GateID
                               INNER JOIN Guard gu ON e.GuardID = gu.GuardID
                               INNER JOIN Purpose pu ON e.PurposeID = pu.PurposeID
                               ORDER BY e.EntryTime DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
