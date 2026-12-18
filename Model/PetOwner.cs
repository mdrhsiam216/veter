namespace VeterinarianManagement.Model
{
    public class PetOwner : User
    {
        public PetOwner() : base()
        {
        }

        public override string GetDashboardTitle()
        {
            return "Pet Owner Dashboard";
        }
    }
}