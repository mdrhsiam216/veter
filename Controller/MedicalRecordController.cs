using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class MedicalRecordController
    {
        public void Add(MedicalRecord r)
        {
            MedicalRecords records = new MedicalRecords();
            records.Add(r);
        }

        public void Update(MedicalRecord r)
        {
            MedicalRecords records = new MedicalRecords();
            records.Update(r);
        }

        public void SoftCancel(int id)
        {
            MedicalRecords records = new MedicalRecords();
            records.SoftCancel(id);
        }

        public void MarkFollowUpBooked(int id)
        {
            MedicalRecords records = new MedicalRecords();
            records.MarkFollowUpBooked(id);
        }

        public bool ExistsForAppointment(int appointmentId)
        {
            MedicalRecords records = new MedicalRecords();
            return records.ExistsForAppointment(appointmentId);
        }

        public MedicalRecord GetById(int id)
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetById(id);
        }

        public List<MedicalRecord> GetByPetId(int petId)
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetByPetId(petId);
        }

        public List<MedicalRecord> GetByDoctorId(int doctorId)
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetByDoctorId(doctorId);
        }

        public List<MedicalRecord> GetAll()
        {
            MedicalRecords records = new MedicalRecords();
            return records.GetAll();
        }

        public List<MedicalRecord> Search(string keyword)
        {
            MedicalRecords records = new MedicalRecords();
            return records.Search(keyword);
        }

        public List<MedicalRecord> SearchByDoctor(int doctorId, string keyword)
        {
            MedicalRecords records = new MedicalRecords();
            return records.SearchByDoctor(doctorId, keyword);
        }
    }
}
