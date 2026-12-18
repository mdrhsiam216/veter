namespace VeterinarianManagement.Model
{
    public class Admin : User
    {
        public Admin() : base()
        {
        }

        public override string GetDashboardTitle()
        {
            return "Admin Dashboard";
        }
    }
}