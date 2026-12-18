using System;

namespace VeterinarianManagement.Model
{
    public class MedicalRecord
    {
        private int id;
        private int petId;
        private int doctorId;
        private int appointmentId;
        private string diagnosis;
        private string treatmentDetails;
        private DateTime visitDate;
        private DateTime followUpDate;
        private string status;

        public MedicalRecord()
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

        public int AppointmentId
        {
            get { return appointmentId; }
            set { appointmentId = value; }
        }

        public string Diagnosis
        {
            get { return diagnosis; }
            set { diagnosis = value; }
        }

        public string TreatmentDetails
        {
            get { return treatmentDetails; }
            set { treatmentDetails = value; }
        }

        public DateTime VisitDate
        {
            get { return visitDate; }
            set { visitDate = value; }
        }

        public DateTime FollowUpDate
        {
            get { return followUpDate; }
            set { followUpDate = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}