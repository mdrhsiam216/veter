namespace VeterinarianManagement.Model
{
    public class Veterinarian : User
    {
        private int doctorId;
        private string specialization;
        private string licenseNumber;

        public Veterinarian() : base()
        {
        }

        public int DoctorId
        {
            get { return doctorId; }
            set { doctorId = value; }
        }

        public string Specialization
        {
            get { return specialization; }
            set { specialization = value; }
        }

        public string LicenseNumber
        {
            get { return licenseNumber; }
            set { licenseNumber = value; }
        }

        public override string GetDashboardTitle()
        {
            return "Veterinarian Dashboard";
        }
    }
}