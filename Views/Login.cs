using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            Panel1.BackColor = Color.FromArgb(70, 0, 0, 0);

            int radius = 25;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(Panel1.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(Panel1.Width - radius, Panel1.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, Panel1.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            Panel1.Region = new Region(path);

            passField.PasswordChar = '*';
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = nameField.Text.Trim();
            string password = passField.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!LoginModel.login(username, password))
            {
                MessageBox.Show("Login failed. Check your name and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form next = null;
            switch (Cookie.Role)
            {
                case "admin":
                    next = new AdminDashboard();
                    break;
                case "veterinarian":
                    next = new VeterinarianDashboard();
                    break;
                case "receptionist":
                    next = new ReceptionistDashboard();
                    break;
                case "petowner":
                    next = new PetOwnerDashboard();
                    break;
                default:
                    MessageBox.Show("Unknown role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoginModel.logout();
                    return;
            }

            next.Show();
            DestroyHandle();
        }

        private void registerLabel_Click(object sender, EventArgs e)
        {
            new Register().Show();
            DestroyHandle();
        }

        private void forgotPassLabel_Click(object sender, EventArgs e)
        {
            new ForgotPassword().Show();
            DestroyHandle();
        }
    }
}