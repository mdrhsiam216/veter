using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class VeterinarianController
    {
        public void Add(Veterinarian v)
        {
            Veterinarians vets = new Veterinarians();
            vets.Add(v);
        }

        public void Update(Veterinarian v)
        {
            Veterinarians vets = new Veterinarians();
            vets.Update(v);
        }

        public void Delete(int doctorId)
        {
            Veterinarians vets = new Veterinarians();
            vets.Delete(doctorId);
        }

        public void DeleteByUserId(int userId)
        {
            Veterinarians vets = new Veterinarians();
            vets.DeleteByUserId(userId);
        }

        public Veterinarian GetById(int doctorId)
        {
            Veterinarians vets = new Veterinarians();
            return vets.GetById(doctorId);
        }

        public Veterinarian GetByUserId(int userId)
        {
            Veterinarians vets = new Veterinarians();
            return vets.GetByUserId(userId);
        }

        public List<Veterinarian> GetAll()
        {
            Veterinarians vets = new Veterinarians();
            return vets.GetAll();
        }
    }
}