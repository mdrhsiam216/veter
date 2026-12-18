using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class Register : Form
    {
        private readonly UserController userController = new UserController();

        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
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

            roleComboBox.SelectedIndex = 0;
            passField.PasswordChar = '*';
            retypePassField.PasswordChar = '*';
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string name = nameField.Text.Trim();
            string pass = passField.Text;
            string retypePass = retypePassField.Text;
            string securityAnswer = securityAnswerField.Text.Trim();
            string email = emailField.Text.Trim();
            string phone = phoneField.Text.Trim();
            string role = Users.NormalizeRole(roleComboBox.Text);

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(retypePass) || string.IsNullOrWhiteSpace(securityAnswer) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                MessageBox.Show("Enter a valid email address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Enter a phone number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (pass != retypePass)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userController.NameExists(name, 0))
            {
                MessageBox.Show("This name is already registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                User user = CreateUserForRole(role);
                user.Name = name;
                user.Password = pass;
                user.SecurityAnswer = securityAnswer;
                user.Email = email;
                user.Phone = phone;
                user.Role = role;

                userController.AddUser(user);

                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new Login().Show();
            DestroyHandle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static User CreateUserForRole(string role)
        {
            if (role == "Admin")
                return new Admin();
            if (role == "Veterinarian")
                return new Veterinarian();
            if (role == "Receptionist")
                return new Receptionist();
            return new PetOwner();
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            new Login().Show();
            DestroyHandle();
        }
    }
}