using System;
using System.Data;
using System.Data.SqlClient;
using FactorMangment.Common;

namespace FactorMangment.Person
{
    public class PersonRepository
    {
        public bool Add(PersonModel person)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "INSERT INTO Person (Name, CNIC, Phone, PersonTypeID) VALUES (@name, @cnic, @phone, @typeId)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@name", person.Name);
                cmd.Parameters.AddWithValue("@cnic", string.IsNullOrEmpty(person.CNIC) ? (object)DBNull.Value : person.CNIC);
                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(person.Phone) ? (object)DBNull.Value : person.Phone);
                cmd.Parameters.AddWithValue("@typeId", person.PersonTypeID);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(PersonModel person)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "UPDATE Person SET Name = @name, CNIC = @cnic, Phone = @phone, PersonTypeID = @typeId WHERE PersonID = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@id", person.PersonID);
                cmd.Parameters.AddWithValue("@name", person.Name);
                cmd.Parameters.AddWithValue("@cnic", string.IsNullOrEmpty(person.CNIC) ? (object)DBNull.Value : person.CNIC);
                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(person.Phone) ? (object)DBNull.Value : person.Phone);
                cmd.Parameters.AddWithValue("@typeId", person.PersonTypeID);
                
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAll()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = @"SELECT p.PersonID, p.Name, p.CNIC, p.Phone, p.PersonTypeID, pt.TypeName 
                               FROM Person p 
                               INNER JOIN PersonType pt ON p.PersonTypeID = pt.PersonTypeID 
                               ORDER BY p.Name";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataTable GetTypes()
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                string sql = "SELECT PersonTypeID, TypeName FROM PersonType";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public bool Delete(int personId)
        {
            using (SqlConnection conn = DB.GetConnection())
            {
                conn.Open();
                
                string checkSql = "SELECT COUNT(*) FROM Entry WHERE PersonID = @id";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@id", personId);
                int count = (int)checkCmd.ExecuteScalar();
                
                if (count > 0)
                    throw new Exception("Cannot delete - person has entry records");
                
                string sql = "DELETE FROM Person WHERE PersonID = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", personId);
                
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
