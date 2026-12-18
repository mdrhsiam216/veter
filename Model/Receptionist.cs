namespace VeterinarianManagement.Model
{
    public class Receptionist : User
    {
        public Receptionist() : base()
        {
        }

        public override string GetDashboardTitle()
        {
            return "Receptionist Dashboard";
        }
    }
}