using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class MedicalRecords
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(MedicalRecord r)
        {
            SqlCommand cmd = sda.GetQuery(
                @"INSERT INTO MedicalRecords (PetId, DoctorId, AppointmentId, Diagnosis, TreatmentDetails, VisitDate, FollowUpDate, Status)
                  VALUES (@petId, @doctorId, @appointmentId, @diagnosis, @treatmentDetails, @visitDate, @followUpDate, @status);");
            BindRecord(cmd, r, false);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(MedicalRecord r)
        {
            SqlCommand cmd = sda.GetQuery(
                @"UPDATE MedicalRecords SET PetId=@petId, DoctorId=@doctorId, AppointmentId=@appointmentId, Diagnosis=@diagnosis,
                  TreatmentDetails=@treatmentDetails, VisitDate=@visitDate, FollowUpDate=@followUpDate, Status=@status WHERE Id=@id;");
            BindRecord(cmd, r, true);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void SoftCancel(int id)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE MedicalRecords SET Status='Cancelled' WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void MarkFollowUpBooked(int id)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE MedicalRecords SET Status='FollowUpBooked' WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public MedicalRecord GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM MedicalRecords WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<MedicalRecord> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<MedicalRecord> GetByPetId(int petId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM MedicalRecords WHERE PetId=@petId;");
            cmd.Parameters.AddWithValue("@petId", petId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetByDoctorId(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM MedicalRecords WHERE DoctorId=@doctorId;");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM MedicalRecords;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> Search(string keyword)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords WHERE Diagnosis LIKE @keyword OR TreatmentDetails LIKE @keyword
                  OR CAST(PetId AS NVARCHAR(20)) LIKE @keyword OR CAST(Id AS NVARCHAR(20)) LIKE @keyword;");
            cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> SearchByDoctor(int doctorId, string keyword)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords WHERE DoctorId=@doctorId AND
                  (Diagnosis LIKE @keyword OR TreatmentDetails LIKE @keyword
                   OR CAST(PetId AS NVARCHAR(20)) LIKE @keyword OR CAST(Id AS NVARCHAR(20)) LIKE @keyword);");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetPendingFollowUps()
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords
                  WHERE FollowUpDate IS NOT NULL
                    AND FollowUpDate >= CAST(GETDATE() AS DATE)
                    AND (Status IS NULL OR Status NOT IN ('Cancelled', 'FollowUpBooked'));");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetPendingFollowUpsByDoctor(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords
                  WHERE DoctorId=@doctorId
                    AND FollowUpDate IS NOT NULL
                    AND FollowUpDate >= CAST(GETDATE() AS DATE)
                    AND (Status IS NULL OR Status NOT IN ('Cancelled', 'FollowUpBooked'));");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetFollowUpsByPetAndDoctor(int petId, int doctorId)
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords
                  WHERE PetId=@petId AND DoctorId=@doctorId
                    AND FollowUpDate IS NOT NULL
                    AND (Status IS NULL OR Status <> 'Cancelled');");
            cmd.Parameters.AddWithValue("@petId", petId);
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<MedicalRecord> GetAllWithFollowUp()
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT * FROM MedicalRecords
                  WHERE FollowUpDate IS NOT NULL
                    AND (Status IS NULL OR Status <> 'Cancelled');");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public bool ExistsForAppointment(int appointmentId)
        {
            if (appointmentId <= 0)
                return false;
            SqlCommand cmd = sda.GetQuery(
                "SELECT COUNT(*) FROM MedicalRecords WHERE AppointmentId=@appointmentId AND (Status IS NULL OR Status <> 'Cancelled');");
            cmd.Parameters.AddWithValue("@appointmentId", appointmentId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            return count > 0;
        }

        private static void BindRecord(SqlCommand cmd, MedicalRecord r, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@id", r.Id);
            cmd.Parameters.AddWithValue("@petId", r.PetId);
            cmd.Parameters.AddWithValue("@doctorId", r.DoctorId);
            cmd.Parameters.AddWithValue("@appointmentId", r.AppointmentId == 0 ? (object)DBNull.Value : r.AppointmentId);
            cmd.Parameters.AddWithValue("@diagnosis", (object)r.Diagnosis ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@treatmentDetails", (object)r.TreatmentDetails ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@visitDate", r.VisitDate == DateTime.MinValue ? (object)DBNull.Value : r.VisitDate);
            cmd.Parameters.AddWithValue("@followUpDate", r.FollowUpDate == DateTime.MinValue ? (object)DBNull.Value : r.FollowUpDate);
            cmd.Parameters.AddWithValue("@status", (object)r.Status ?? DBNull.Value);
        }

        private List<MedicalRecord> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<MedicalRecord> list = new List<MedicalRecord>();

            using (reader)
            {
                while (reader.Read())
                {
                    MedicalRecord r = new MedicalRecord();
                    r.Id = reader.GetInt32(0);
                    r.PetId = reader.GetInt32(1);
                    r.DoctorId = reader.GetInt32(2);
                    r.AppointmentId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                    r.Diagnosis = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    r.TreatmentDetails = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    r.VisitDate = reader.IsDBNull(6) ? DateTime.MinValue : reader.GetDateTime(6);
                    r.FollowUpDate = reader.IsDBNull(7) ? DateTime.MinValue : reader.GetDateTime(7);
                    r.Status = reader.IsDBNull(8) ? "" : reader.GetString(8);
                    list.Add(r);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}