using System;

namespace VeterinarianManagement.Model
{
    public class Appointment
    {
        private int id;
        private int petId;
        private int doctorId;
        private DateTime appointmentDate;
        private string appointmentTime;
        private string status;

        public Appointment()
        {
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int PetId
        {
            get { return petId; }
            set { petId = value; }
        }

        public int DoctorId
        {
            get { return doctorId; }
            set { doctorId = value; }
        }

        public DateTime AppointmentDate
        {
            get { return appointmentDate; }
            set { appointmentDate = value; }
        }

        public string AppointmentTime
        {
            get { return appointmentTime; }
            set { appointmentTime = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}