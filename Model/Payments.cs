using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Payments
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(Payment p)
        {
            SqlCommand cmd = sda.GetQuery(
                "INSERT INTO Payments (OwnerId, PetId, Amount, PaymentDate, Note) VALUES (@ownerId, @petId, @amount, @paymentDate, @note);");
            Bind(cmd, p, false);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(Payment p)
        {
            SqlCommand cmd = sda.GetQuery(
                "UPDATE Payments SET OwnerId=@ownerId, PetId=@petId, Amount=@amount, PaymentDate=@paymentDate, Note=@note WHERE Id=@id;");
            Bind(cmd, p, true);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Delete(int id)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Payments WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Payment GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Payments WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<Payment> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<Payment> GetByOwnerId(int ownerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Payments WHERE OwnerId=@ownerId;");
            cmd.Parameters.AddWithValue("@ownerId", ownerId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Payment> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Payments;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private static void Bind(SqlCommand cmd, Payment p, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Parameters.AddWithValue("@ownerId", p.OwnerId);
            cmd.Parameters.AddWithValue("@petId", p.PetId == 0 ? (object)DBNull.Value : p.PetId);
            cmd.Parameters.AddWithValue("@amount", p.Amount);
            cmd.Parameters.AddWithValue("@paymentDate", p.PaymentDate == DateTime.MinValue ? (object)DBNull.Value : p.PaymentDate);
            cmd.Parameters.AddWithValue("@note", (object)p.Note ?? DBNull.Value);
        }

        private List<Payment> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Payment> list = new List<Payment>();

            using (reader)
            {
                while (reader.Read())
                {
                    Payment p = new Payment();
                    p.Id = reader.GetInt32(0);
                    p.OwnerId = reader.GetInt32(1);
                    p.PetId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    p.Amount = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3);
                    p.PaymentDate = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4);
                    p.Note = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    list.Add(p);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}