using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Prescriptions
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(Prescription p)
        {
            SqlCommand cmd = sda.GetQuery(
                @"INSERT INTO Prescriptions (RecordId, MedicineName, Dosage, Instructions, DurationDays, PrescriptionDate, Status)
                  VALUES (@recordId, @medicineName, @dosage, @instructions, @durationDays, @prescriptionDate, @status);");
            Bind(cmd, p, false);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(Prescription p)
        {
            SqlCommand cmd = sda.GetQuery(
                @"UPDATE Prescriptions SET RecordId=@recordId, MedicineName=@medicineName, Dosage=@dosage, Instructions=@instructions,
                  DurationDays=@durationDays, PrescriptionDate=@prescriptionDate, Status=@status WHERE Id=@id;");
            Bind(cmd, p, true);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Cancel(int id)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Prescriptions SET Status='Cancelled' WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Prescription GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Prescriptions WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<Prescription> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<Prescription> GetByRecordId(int recordId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Prescriptions WHERE RecordId=@recordId;");
            cmd.Parameters.AddWithValue("@recordId", recordId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Prescription> GetByDoctorId(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT p.* FROM Prescriptions p
                  INNER JOIN MedicalRecords m ON m.Id = p.RecordId
                  WHERE m.DoctorId=@doctorId;");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Prescription> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Prescriptions;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private static void Bind(SqlCommand cmd, Prescription p, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Parameters.AddWithValue("@recordId", p.RecordId);
            cmd.Parameters.AddWithValue("@medicineName", (object)p.MedicineName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dosage", (object)p.Dosage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@instructions", (object)p.Instructions ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@durationDays", p.DurationDays);
            cmd.Parameters.AddWithValue("@prescriptionDate", p.PrescriptionDate == DateTime.MinValue ? (object)DBNull.Value : p.PrescriptionDate);
            cmd.Parameters.AddWithValue("@status", (object)p.Status ?? DBNull.Value);
        }

        private List<Prescription> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Prescription> list = new List<Prescription>();

            using (reader)
            {
                while (reader.Read())
                {
                    Prescription p = new Prescription();
                    p.Id = reader.GetInt32(0);
                    p.RecordId = reader.GetInt32(1);
                    p.MedicineName = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    p.Dosage = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    p.Instructions = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    p.DurationDays = reader.IsDBNull(5) ? 0 : reader.GetInt32(5);
                    p.PrescriptionDate = reader.IsDBNull(6) ? DateTime.MinValue : reader.GetDateTime(6);
                    p.Status = reader.IsDBNull(7) ? "" : reader.GetString(7);
                    list.Add(p);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}