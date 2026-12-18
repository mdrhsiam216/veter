using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PetOwnerDashboard : Form
    {
        public PetOwnerDashboard()
        {
            InitializeComponent();
        }

        private void PetOwnerDashboard_Load(object sender, EventArgs e)
        {
            mainPanel.BackColor = Color.FromArgb(90, 0, 80, 70);
            int radius = 25;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(mainPanel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(mainPanel.Width - radius, mainPanel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, mainPanel.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            mainPanel.Region = new Region(path);

            string userName = LoginModel.GetUserName(Cookie.UserId);
            welcomeLabel.Text = "Welcome, " + userName + " (Pet Owner)";
        }

        private void myPetsButton_Click(object sender, EventArgs e)
        {
            new MyPetsForm().Show();
            DestroyHandle();
        }

        private void requestAppointmentButton_Click(object sender, EventArgs e)
        {
            new RequestAppointmentForm().Show();
            DestroyHandle();
        }

        private void medicalHistoryButton_Click(object sender, EventArgs e)
        {
            new OwnerMedicalHistoryForm().Show();
            DestroyHandle();
        }

        private void prescriptionsButton_Click(object sender, EventArgs e)
        {
            new OwnerPrescriptionsForm().Show();
            DestroyHandle();
        }

        private void vaccinationsButton_Click(object sender, EventArgs e)
        {
            new OwnerVaccinationsForm().Show();
            DestroyHandle();
        }

        private void myProfileButton_Click(object sender, EventArgs e)
        {
            new PetOwnerProfileForm().Show();
            DestroyHandle();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            LoginModel.logout();
            new Login().Show();
            DestroyHandle();
        }
    }
}