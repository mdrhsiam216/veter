using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class VaccinationRecords
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(VaccinationRecord v)
        {
            SqlCommand cmd = sda.GetQuery(
                @"INSERT INTO VaccinationRecords (PetId, DoctorId, VaccineName, VaccinationDate, NextDueDate, Status)
                  VALUES (@petId, @doctorId, @vaccineName, @vaccinationDate, @nextDueDate, @status);");
            Bind(cmd, v, false);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(VaccinationRecord v)
        {
            SqlCommand cmd = sda.GetQuery(
                @"UPDATE VaccinationRecords SET PetId=@petId, DoctorId=@doctorId, VaccineName=@vaccineName,
                  VaccinationDate=@vaccinationDate, NextDueDate=@nextDueDate, Status=@status WHERE Id=@id;");
            Bind(cmd, v, true);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Cancel(int id)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE VaccinationRecords SET Status='Cancelled' WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public VaccinationRecord GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM VaccinationRecords WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<VaccinationRecord> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<VaccinationRecord> GetByPetId(int petId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM VaccinationRecords WHERE PetId=@petId;");
            cmd.Parameters.AddWithValue("@petId", petId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<VaccinationRecord> GetByDoctorId(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM VaccinationRecords WHERE DoctorId=@doctorId;");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<VaccinationRecord> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM VaccinationRecords;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private static void Bind(SqlCommand cmd, VaccinationRecord v, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@id", v.Id);
            cmd.Parameters.AddWithValue("@petId", v.PetId);
            cmd.Parameters.AddWithValue("@doctorId", v.DoctorId);
            cmd.Parameters.AddWithValue("@vaccineName", (object)v.VaccineName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@vaccinationDate", v.VaccinationDate == DateTime.MinValue ? (object)DBNull.Value : v.VaccinationDate);
            cmd.Parameters.AddWithValue("@nextDueDate", v.NextDueDate == DateTime.MinValue ? (object)DBNull.Value : v.NextDueDate);
            cmd.Parameters.AddWithValue("@status", (object)v.Status ?? DBNull.Value);
        }

        private List<VaccinationRecord> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<VaccinationRecord> list = new List<VaccinationRecord>();

            using (reader)
            {
                while (reader.Read())
                {
                    VaccinationRecord v = new VaccinationRecord();
                    v.Id = reader.GetInt32(0);
                    v.PetId = reader.GetInt32(1);
                    v.DoctorId = reader.GetInt32(2);
                    v.VaccineName = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    v.VaccinationDate = reader.IsDBNull(4) ? DateTime.MinValue : reader.GetDateTime(4);
                    v.NextDueDate = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5);
                    v.Status = reader.IsDBNull(6) ? "" : reader.GetString(6);
                    list.Add(v);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}