using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class FollowUpController
    {
        public List<MedicalRecord> GetPendingFollowUps()
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetPendingFollowUps();
        }

        public List<MedicalRecord> GetPendingFollowUpsByDoctor(int doctorId)
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetPendingFollowUpsByDoctor(doctorId);
        }

        public List<MedicalRecord> GetAllMedicalRecordsWithFollowUp()
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetAllWithFollowUp();
        }

        public void MarkFollowUpBooked(int medicalRecordId)
        {
            MedicalRecords records = new MedicalRecords();
            records.MarkFollowUpBooked(medicalRecordId);
        }

        public List<MedicalRecord> GetByPetId(int petId)
        {
            MedicalRecords records = new MedicalRecords();
            List<MedicalRecord> all = records.GetByPetId(petId);
            List<MedicalRecord> followUps = new List<MedicalRecord>();
            foreach (MedicalRecord r in all)
            {
                if (r.FollowUpDate != System.DateTime.MinValue &&
                    !string.Equals(r.Status, "Cancelled", System.StringComparison.OrdinalIgnoreCase))
                {
                    followUps.Add(r);
                }
            }
            return followUps;
        }

        public List<MedicalRecord> GetByPetIdForDoctor(int petId, int doctorId)
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetFollowUpsByPetAndDoctor(petId, doctorId);
        }
    }
}
