using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class PetController
    {
        public void Add(Pet p)
        {
            Pets pets = new Pets();
            pets.Add(p);
        }

        public void Update(Pet p)
        {
            Pets pets = new Pets();
            pets.Update(p);
        }

        public void Delete(int id)
        {
            Pets pets = new Pets();
            pets.Delete(id);
        }

        public Pet GetById(int id)
        {
            Pets pets = new Pets();
            return pets.GetById(id);
        }

        public List<Pet> GetByOwnerId(int ownerId)
        {
            Pets pets = new Pets();
            return pets.GetByOwnerId(ownerId);
        }

        public List<Pet> GetAll()
        {
            Pets pets = new Pets();
            return pets.GetAll();
        }

        public List<Pet> SearchByNameOrId(string keyword)
        {
            Pets pets = new Pets();
            return pets.SearchByNameOrId(keyword);
        }
    }
}