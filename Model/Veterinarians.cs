using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Veterinarians
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(Veterinarian v)
        {
            SqlCommand cmd = sda.GetQuery(
                "INSERT INTO Veterinarians (UserId, Specialization, LicenseNumber) VALUES (@userId, @specialization, @licenseNumber);");
            cmd.Parameters.AddWithValue("@userId", v.UserId);
            cmd.Parameters.AddWithValue("@specialization", (object)v.Specialization ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@licenseNumber", (object)v.LicenseNumber ?? DBNull.Value);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(Veterinarian v)
        {
            SqlCommand cmd = sda.GetQuery(
                "UPDATE Veterinarians SET UserId=@userId, Specialization=@specialization, LicenseNumber=@licenseNumber WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", v.DoctorId);
            cmd.Parameters.AddWithValue("@userId", v.UserId);
            cmd.Parameters.AddWithValue("@specialization", (object)v.Specialization ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@licenseNumber", (object)v.LicenseNumber ?? DBNull.Value);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Delete(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Veterinarians WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", doctorId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteByUserId(int userId)
        {
            Veterinarian vet = GetByUserId(userId);
            if (vet != null)
                Delete(vet.DoctorId);
        }

        public Veterinarian GetById(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT v.Id, v.UserId, v.Specialization, v.LicenseNumber,
                  u.Name, u.Password, u.SecurityAnswer, u.Email, u.Phone, u.Role
                  FROM Veterinarians v INNER JOIN Users u ON v.UserId = u.Id WHERE v.Id=@id;");
            cmd.Parameters.AddWithValue("@id", doctorId);
            cmd.CommandType = CommandType.Text;
            List<Veterinarian> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public Veterinarian GetByUserId(int userId)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT v.Id, v.UserId, v.Specialization, v.LicenseNumber,
                  u.Name, u.Password, u.SecurityAnswer, u.Email, u.Phone, u.Role
                  FROM Veterinarians v INNER JOIN Users u ON v.UserId = u.Id WHERE v.UserId=@userId;");
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.CommandType = CommandType.Text;
            List<Veterinarian> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<Veterinarian> GetAll()
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT v.Id, v.UserId, v.Specialization, v.LicenseNumber,
                  u.Name, u.Password, u.SecurityAnswer, u.Email, u.Phone, u.Role
                  FROM Veterinarians v INNER JOIN Users u ON v.UserId = u.Id;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private List<Veterinarian> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Veterinarian> list = new List<Veterinarian>();

            using (reader)
            {
                while (reader.Read())
                {
                    Veterinarian v = new Veterinarian();
                    v.DoctorId = reader.GetInt32(0);
                    v.UserId = reader.GetInt32(1);
                    v.Specialization = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    v.LicenseNumber = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    v.Name = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    v.Password = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    v.SecurityAnswer = reader.IsDBNull(6) ? "" : reader.GetString(6);
                    v.Email = reader.IsDBNull(7) ? "" : reader.GetString(7);
                    v.Phone = reader.IsDBNull(8) ? "" : reader.GetString(8);
                    v.Role = reader.IsDBNull(9) ? "Veterinarian" : reader.GetString(9);
                    list.Add(v);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}