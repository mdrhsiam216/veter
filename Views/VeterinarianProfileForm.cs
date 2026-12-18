using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class VeterinarianProfileForm : Form
    {
        private readonly UserController userController = new UserController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private Veterinarian loadedVet;

        public VeterinarianProfileForm()
        {
            InitializeComponent();
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void VeterinarianProfileForm_Load(object sender, EventArgs e)
        {
            passwordField.PasswordChar = '*';
            loadedVet = veterinarianController.GetByUserId(Cookie.UserId);
            if (loadedVet == null)
            {
                MessageBox.Show("Veterinarian record not found.");
                updateButton.Enabled = false;
                return;
            }
            userIdField.Text = loadedVet.UserId.ToString();
            doctorIdField.Text = loadedVet.DoctorId.ToString();
            nameField.Text = loadedVet.Name;
            emailField.Text = loadedVet.Email;
            phoneField.Text = loadedVet.Phone;
            passwordField.Text = loadedVet.Password;
            securityAnswerField.Text = loadedVet.SecurityAnswer;
            specializationField.Text = loadedVet.Specialization;
            licenseField.Text = loadedVet.LicenseNumber;
            userIdField.ReadOnly = true;
            doctorIdField.ReadOnly = true;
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
            if (userController.NameExists(nameField.Text.Trim(), loadedVet.UserId))
            {
                MessageBox.Show("This name is already in use.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (loadedVet == null) return;
            if (!ValidateProfile()) return;
            try
            {
                if (string.IsNullOrWhiteSpace(passwordField.Text))
                {
                    MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Veterinarian vetUser = new Veterinarian
                {
                    UserId = loadedVet.UserId,
                    Name = nameField.Text.Trim(),
                    Email = emailField.Text.Trim(),
                    Phone = phoneField.Text.Trim(),
                    Password = passwordField.Text,
                    SecurityAnswer = securityAnswerField.Text.Trim(),
                    Role = string.IsNullOrEmpty(loadedVet.Role) ? "Veterinarian" : loadedVet.Role,
                    DoctorId = loadedVet.DoctorId,
                    Specialization = specializationField.Text.Trim(),
                    LicenseNumber = licenseField.Text.Trim()
                };
                userController.UpdateUser(vetUser);
                veterinarianController.Update(vetUser);
                loadedVet = veterinarianController.GetByUserId(Cookie.UserId);
                MessageBox.Show("Profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}
