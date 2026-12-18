using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Appointments
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(Appointment a)
        {
            SqlCommand cmd = sda.GetQuery(
                "INSERT INTO Appointments (PetId, DoctorId, AppointmentDate, AppointmentTime, Status) VALUES (@petId, @doctorId, @appointmentDate, @appointmentTime, @status);");
            BindAppointment(cmd, a, false);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(Appointment a)
        {
            SqlCommand cmd = sda.GetQuery(
                "UPDATE Appointments SET PetId=@petId, DoctorId=@doctorId, AppointmentDate=@appointmentDate, AppointmentTime=@appointmentTime, Status=@status WHERE Id=@id;");
            BindAppointment(cmd, a, true);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateStatus(int id, string status)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Appointments SET Status=@status WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Delete(int id)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Appointments WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Appointment GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Appointments WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<Appointment> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<Appointment> GetByDoctorId(int doctorId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Appointments WHERE DoctorId=@doctorId;");
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Appointment> GetByPetId(int petId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Appointments WHERE PetId=@petId;");
            cmd.Parameters.AddWithValue("@petId", petId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Appointment> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Appointments;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Appointment> GetPendingFollowUps()
        {
            SqlCommand cmd = sda.GetQuery(
                @"SELECT DISTINCT a.* FROM Appointments a
                  INNER JOIN MedicalRecords m ON m.AppointmentId = a.Id
                  WHERE m.FollowUpDate IS NOT NULL
                    AND m.FollowUpDate >= CAST(GETDATE() AS DATE)
                    AND (m.Status IS NULL OR m.Status NOT IN ('Cancelled', 'FollowUpBooked'));");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private static void BindAppointment(SqlCommand cmd, Appointment a, bool includeId)
        {
            if (includeId)
                cmd.Parameters.AddWithValue("@id", a.Id);
            cmd.Parameters.AddWithValue("@petId", a.PetId);
            cmd.Parameters.AddWithValue("@doctorId", a.DoctorId);
            cmd.Parameters.AddWithValue("@appointmentDate", a.AppointmentDate == DateTime.MinValue ? (object)DBNull.Value : a.AppointmentDate);
            cmd.Parameters.AddWithValue("@appointmentTime", (object)a.AppointmentTime ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", (object)a.Status ?? DBNull.Value);
        }

        private List<Appointment> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Appointment> list = new List<Appointment>();

            using (reader)
            {
                while (reader.Read())
                {
                    Appointment a = new Appointment();
                    a.Id = reader.GetInt32(0);
                    a.PetId = reader.GetInt32(1);
                    a.DoctorId = reader.GetInt32(2);
                    a.AppointmentDate = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3);
                    a.AppointmentTime = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    a.Status = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    list.Add(a);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}