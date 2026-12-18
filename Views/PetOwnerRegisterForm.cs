using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PetOwnerRegisterForm : Form
    {
        private readonly UserController userController = new UserController();

        public PetOwnerRegisterForm()
        {
            InitializeComponent();
        }

        private void PetOwnerRegisterForm_Load(object sender, EventArgs e)
        {
            if (passwordTextBox != null)
                passwordTextBox.PasswordChar = '*';
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                MessageBox.Show("Password is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(emailTextBox.Text) || !emailTextBox.Text.Contains("@"))
            {
                MessageBox.Show("Enter a valid email address.");
                return;
            }
            if (string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                MessageBox.Show("Enter a phone number.");
                return;
            }
            if (userController.NameExists(name, 0))
            {
                MessageBox.Show("A user with this name already exists.");
                return;
            }

            try
            {
                PetOwner owner = new PetOwner();
                owner.Name = name;
                owner.Password = passwordTextBox.Text;
                owner.Email = emailTextBox.Text.Trim();
                owner.Phone = phoneTextBox.Text.Trim();
                owner.SecurityAnswer = securityAnswerTextBox.Text.Trim();
                owner.Role = Users.NormalizeRole("PetOwner");
                userController.AddUser(owner);
                MessageBox.Show("Pet owner registered successfully.");
                nameTextBox.Clear();
                passwordTextBox.Clear();
                emailTextBox.Clear();
                phoneTextBox.Clear();
                securityAnswerTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new ReceptionistDashboard().Show();
            DestroyHandle();
        }
    }
}