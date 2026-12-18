namespace VeterinarianManagement.Model
{
    public class Pet
    {
        private int id;
        private string name;
        private string petType;
        private string breed;
        private int age;
        private string gender;
        private int ownerId;

        public Pet()
        {
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string PetType
        {
            get { return petType; }
            set { petType = value; }
        }

        public string Breed
        {
            get { return breed; }
            set { breed = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public string Gender
        {
            get { return gender; }
            set { gender = value; }
        }

        public int OwnerId
        {
            get { return ownerId; }
            set { ownerId = value; }
        }
    }
}