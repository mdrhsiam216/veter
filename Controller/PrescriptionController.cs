using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class PrescriptionController
    {
        public void Add(Prescription p)
        {
            Prescriptions prescriptions = new Prescriptions();
            prescriptions.Add(p);
        }

        public void Update(Prescription p)
        {
            Prescriptions prescriptions = new Prescriptions();
            prescriptions.Update(p);
        }

        public void Cancel(int id)
        {
            Prescriptions prescriptions = new Prescriptions();
            prescriptions.Cancel(id);
        }

        public Prescription GetById(int id)
        {
            Prescriptions prescriptions = new Prescriptions();
            return prescriptions.GetById(id);
        }

        public List<Prescription> GetByRecordId(int recordId)
        {
            Prescriptions prescriptions = new Prescriptions();
            return prescriptions.GetByRecordId(recordId);
        }

        public List<Prescription> GetByDoctorId(int doctorId)
        {
            Prescriptions prescriptions = new Prescriptions();
            return prescriptions.GetByDoctorId(doctorId);
        }

        public List<Prescription> GetAll()
        {
            Prescriptions prescriptions = new Prescriptions();
            return prescriptions.GetAll();
        }
    }
}
