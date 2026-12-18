using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PetOwnerProfileForm : Form
    {
        private readonly UserController userController = new UserController();
        private User loadedUser;

        public PetOwnerProfileForm()
        {
            InitializeComponent();
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void PetOwnerProfileForm_Load(object sender, EventArgs e)
        {
            passwordField.PasswordChar = '*';
            loadedUser = userController.GetUserById(Cookie.UserId);
            if (loadedUser == null)
            {
                MessageBox.Show("Could not load profile.");
                updateButton.Enabled = false;
                return;
            }
            userIdField.Text = loadedUser.UserId.ToString();
            nameField.Text = loadedUser.Name;
            emailField.Text = loadedUser.Email;
            phoneField.Text = loadedUser.Phone;
            passwordField.Text = loadedUser.Password;
            securityAnswerField.Text = loadedUser.SecurityAnswer;
            roleField.Text = "PetOwner";
            userIdField.ReadOnly = true;
            roleField.ReadOnly = true;
        }

        private bool ValidateProfile()
        {
            if (string.IsNullOrWhiteSpace(nameField.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(emailField.Text) || !emailField.Text.Contains("@"))
            {
                MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(phoneField.Text))
            {
                MessageBox.Show("Enter a phone number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (userController.NameExists(nameField.Text.Trim(), loadedUser.UserId))
            {
                MessageBox.Show("This name is already in use.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (loadedUser == null) return;
            if (!ValidateProfile()) return;
            try
            {
                if (string.IsNullOrWhiteSpace(passwordField.Text))
                {
                    MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PetOwner owner = new PetOwner
                {
                    UserId = loadedUser.UserId,
                    Name = nameField.Text.Trim(),
                    Email = emailField.Text.Trim(),
                    Phone = phoneField.Text.Trim(),
                    Password = passwordField.Text,
                    SecurityAnswer = securityAnswerField.Text.Trim(),
                    Role = string.IsNullOrEmpty(loadedUser.Role) ? "PetOwner" : loadedUser.Role
                };
                userController.UpdateUser(owner);
                loadedUser = userController.GetUserById(Cookie.UserId);
                MessageBox.Show("Profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}