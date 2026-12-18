using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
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
            welcomeLabel.Text = "Welcome, " + userName + " (Admin)";
        }

        private void manageUsersButton_Click(object sender, EventArgs e)
        {
            new ManageUsersForm().Show();
            DestroyHandle();
        }

        private void manageVetsButton_Click(object sender, EventArgs e)
        {
            new ManageVeterinariansForm().Show();
            DestroyHandle();
        }

        private void reportsButton_Click(object sender, EventArgs e)
        {
            new AdminReportsForm().Show();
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