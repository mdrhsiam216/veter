using System;
using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class AppointmentController
    {
        public void Add(Appointment a)
        {
            Appointments appointments = new Appointments();
            appointments.Add(a);
        }

        public void Update(Appointment a)
        {
            Appointments appointments = new Appointments();
            appointments.Update(a);
        }

        public void UpdateStatus(int id, string status)
        {
            Appointments appointments = new Appointments();
            appointments.UpdateStatus(id, status);
        }

        public void Delete(int id)
        {
            Appointments appointments = new Appointments();
            appointments.Delete(id);
        }

        public Appointment GetById(int id)
        {
            Appointments appointments = new Appointments();
            return appointments.GetById(id);
        }

        public List<Appointment> GetByDoctorId(int doctorId)
        {
            Appointments appointments = new Appointments();
            return appointments.GetByDoctorId(doctorId);
        }

        public List<Appointment> GetByPetId(int petId)
        {
            Appointments appointments = new Appointments();
            return appointments.GetByPetId(petId);
        }

        public List<Appointment> GetAll()
        {
            Appointments appointments = new Appointments();
            return appointments.GetAll();
        }

        public List<Appointment> GetPendingFollowUps()
        {
            Appointments appointments = new Appointments();
            return appointments.GetPendingFollowUps();
        }
    }
}
