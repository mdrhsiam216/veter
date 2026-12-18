using System;

namespace VeterinarianManagement.Model
{
    public class Prescription
    {
        private int id;
        private int recordId;
        private string medicineName;
        private string dosage;
        private string instructions;
        private int durationDays;
        private DateTime prescriptionDate;
        private string status;

        public Prescription()
        {
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int RecordId
        {
            get { return recordId; }
            set { recordId = value; }
        }

        public string MedicineName
        {
            get { return medicineName; }
            set { medicineName = value; }
        }

        public string Dosage
        {
            get { return dosage; }
            set { dosage = value; }
        }

        public string Instructions
        {
            get { return instructions; }
            set { instructions = value; }
        }

        public int DurationDays
        {
            get { return durationDays; }
            set { durationDays = value; }
        }

        public DateTime PrescriptionDate
        {
            get { return prescriptionDate; }
            set { prescriptionDate = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}