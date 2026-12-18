using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class VaccinationController
    {
        public void Add(VaccinationRecord v)
        {
            VaccinationRecords records = new VaccinationRecords();
            records.Add(v);
        }

        public void Update(VaccinationRecord v)
        {
            VaccinationRecords records = new VaccinationRecords();
            records.Update(v);
        }

        public void Cancel(int id)
        {
            VaccinationRecords records = new VaccinationRecords();
            records.Cancel(id);
        }

        public VaccinationRecord GetById(int id)
        {
            VaccinationRecords records = new VaccinationRecords();
            return records.GetById(id);
        }

        public List<VaccinationRecord> GetByPetId(int petId)
        {
            VaccinationRecords records = new VaccinationRecords();
            return records.GetByPetId(petId);
        }

        public List<VaccinationRecord> GetByDoctorId(int doctorId)
        {
            VaccinationRecords records = new VaccinationRecords();
            return records.GetByDoctorId(doctorId);
        }

        public List<VaccinationRecord> GetAll()
        {
            VaccinationRecords records = new VaccinationRecords();
            return records.GetAll();
        }
    }
}
