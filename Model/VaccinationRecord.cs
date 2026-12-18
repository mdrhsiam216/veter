using System;

namespace VeterinarianManagement.Model
{
    public class VaccinationRecord
    {
        private int id;
        private int petId;
        private int doctorId;
        private string vaccineName;
        private DateTime vaccinationDate;
        private DateTime nextDueDate;
        private string status;

        public VaccinationRecord()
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

        public string VaccineName
        {
            get { return vaccineName; }
            set { vaccineName = value; }
        }

        public DateTime VaccinationDate
        {
            get { return vaccinationDate; }
            set { vaccinationDate = value; }
        }

        public DateTime NextDueDate
        {
            get { return nextDueDate; }
            set { nextDueDate = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}