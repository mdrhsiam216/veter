using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class ReceptionistDashboard : Form
    {
        public ReceptionistDashboard()
        {
            InitializeComponent();
        }

        private void ReceptionistDashboard_Load(object sender, EventArgs e)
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
            welcomeLabel.Text = "Welcome, " + userName + " (Receptionist)";
        }

        private void registerOwnerButton_Click(object sender, EventArgs e)
        {
            new PetOwnerRegisterForm().Show();
            DestroyHandle();
        }

        private void registerPetButton_Click(object sender, EventArgs e)
        {
            new PetRegisterForm().Show();
            DestroyHandle();
        }

        private void appointmentButton_Click(object sender, EventArgs e)
        {
            new AppointmentCreateForm().Show();
            DestroyHandle();
        }

        private void followUpButton_Click(object sender, EventArgs e)
        {
            new ReceptionistFollowUpForm().Show();
            DestroyHandle();
        }

        private void paymentsButton_Click(object sender, EventArgs e)
        {
            new PaymentsForm().Show();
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