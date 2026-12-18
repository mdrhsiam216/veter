using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class ManageUsersForm : Form
    {
        private readonly UserController userController = new UserController();
        private readonly VeterinarianController vetController = new VeterinarianController();
        private int selectedUserId;
        private string selectedUserStoredRole;

        public ManageUsersForm()
        {
            InitializeComponent();
            roleComboBox.Items.AddRange(new object[] { "Admin", "Veterinarian", "Receptionist", "PetOwner" });
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = '*';
            FormUiHelper.ConfigureGrid(usersGrid);
            LoadUsers();
            UpdateVetFieldsVisibility();
        }

        private void LoadUsers()
        {
            List<User> users = userController.GetAllUsers();
            usersGrid.DataSource = null;
            usersGrid.AutoGenerateColumns = true;
            usersGrid.DataSource = users;
            if (usersGrid.Columns["Password"] != null)
                usersGrid.Columns["Password"].Visible = false;
            if (usersGrid.Columns["SecurityAnswer"] != null)
                usersGrid.Columns["SecurityAnswer"].Visible = false;
        }

        private void usersGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (usersGrid.SelectedRows.Count == 0)
                return;
            User u = usersGrid.SelectedRows[0].DataBoundItem as User;
            if (u == null)
                return;
            selectedUserId = u.UserId;
            selectedUserStoredRole = u.Role;
            nameTextBox.Text = u.Name;
            passwordTextBox.Text = u.Password;
            emailTextBox.Text = u.Email;
            phoneTextBox.Text = u.Phone;
            securityAnswerTextBox.Text = u.SecurityAnswer;
            string displayRole = NormalizeRoleForCombo(u.Role);
            if (roleComboBox.Items.Contains(displayRole))
                roleComboBox.SelectedItem = displayRole;
            else
                roleComboBox.SelectedIndex = -1;

            Veterinarian vet = vetController.GetByUserId(u.UserId);
            if (vet != null)
            {
                specializationTextBox.Text = vet.Specialization;
                licenseTextBox.Text = vet.LicenseNumber;
            }
            else
            {
                specializationTextBox.Text = "General";
                licenseTextBox.Text = "N/A";
            }
            UpdateVetFieldsVisibility();
        }

        private static string NormalizeRoleForCombo(string role)
        {
            return Users.NormalizeRole(role);
        }

        private void roleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateVetFieldsVisibility();
        }

        private void UpdateVetFieldsVisibility()
        {
            bool isVet = roleComboBox.SelectedItem != null && roleComboBox.SelectedItem.ToString() == "Veterinarian";
            specializationLabel.Visible = isVet;
            specializationTextBox.Visible = isVet;
            licenseLabel.Visible = isVet;
            licenseTextBox.Visible = isVet;
        }

        private User BuildUserFromFields(string role)
        {
            if (role == "Admin")
                return new Admin();
            if (role == "Veterinarian")
                return new Veterinarian();
            if (role == "Receptionist")
                return new Receptionist();
            return new PetOwner();
        }

        private bool ValidateFields(bool isUpdate)
        {
            if (isUpdate && selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user from the grid.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Name is required.");
                return false;
            }
            if (!isUpdate && string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                MessageBox.Show("Password is required.");
                return false;
            }
            if (roleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.");
                return false;
            }
            return true;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields(false))
                return;

            string role = Users.NormalizeRole(roleComboBox.SelectedItem.ToString());
            string name = nameTextBox.Text.Trim();
            if (userController.NameExists(name, 0))
            {
                MessageBox.Show("A user with this name already exists.");
                return;
            }

            try
            {
                User u = BuildUserFromFields(role);
                u.Name = name;
                u.Password = passwordTextBox.Text;
                u.Email = emailTextBox.Text.Trim();
                u.Phone = phoneTextBox.Text.Trim();
                u.SecurityAnswer = securityAnswerTextBox.Text.Trim();
                u.Role = role;

                int newUserId = userController.AddUser(u);
                if (newUserId <= 0)
                {
                    MessageBox.Show("User could not be created.");
                    return;
                }

                if (role == "Veterinarian")
                {
                    Veterinarian vet = new Veterinarian();
                    vet.UserId = newUserId;
                    vet.Specialization = string.IsNullOrWhiteSpace(specializationTextBox.Text) ? "General" : specializationTextBox.Text.Trim();
                    vet.LicenseNumber = string.IsNullOrWhiteSpace(licenseTextBox.Text) ? "N/A" : licenseTextBox.Text.Trim();
                    vetController.Add(vet);
                }

                MessageBox.Show("User added successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields(true))
                return;

            string role = Users.NormalizeRole(roleComboBox.SelectedItem.ToString());
            string name = nameTextBox.Text.Trim();
            if (userController.NameExists(name, selectedUserId))
            {
                MessageBox.Show("A user with this name already exists.");
                return;
            }

            try
            {
                User existing = userController.GetUserById(selectedUserId);
                if (existing == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }

                User u = BuildUserFromFields(role);
                u.UserId = selectedUserId;
                u.Name = name;
                u.Password = passwordTextBox.Text;
                u.Email = emailTextBox.Text.Trim();
                u.Phone = phoneTextBox.Text.Trim();
                u.SecurityAnswer = securityAnswerTextBox.Text.Trim();
                u.Role = role;
                userController.UpdateUser(u);

                if (role == "Veterinarian")
                {
                    Veterinarian vetExisting = vetController.GetByUserId(selectedUserId);
                    string spec = string.IsNullOrWhiteSpace(specializationTextBox.Text) ? "General" : specializationTextBox.Text.Trim();
                    string lic = string.IsNullOrWhiteSpace(licenseTextBox.Text) ? "N/A" : licenseTextBox.Text.Trim();
                    if (vetExisting == null)
                    {
                        Veterinarian vet = new Veterinarian();
                        vet.UserId = selectedUserId;
                        vet.Specialization = spec;
                        vet.LicenseNumber = lic;
                        vetController.Add(vet);
                    }
                    else
                    {
                        vetExisting.Specialization = spec;
                        vetExisting.LicenseNumber = lic;
                        vetController.Update(vetExisting);
                    }
                }
                else if (string.Equals(Users.NormalizeRole(selectedUserStoredRole), "Veterinarian", StringComparison.OrdinalIgnoreCase))
                {
                    vetController.DeleteByUserId(selectedUserId);
                }

                selectedUserStoredRole = role;
                MessageBox.Show("User updated successfully.");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }
            DialogResult dr = MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo);
            if (dr != DialogResult.Yes)
                return;
            try
            {
                userController.DeleteUser(selectedUserId);
                MessageBox.Show("User deleted.");
                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedUserId = 0;
            selectedUserStoredRole = null;
            nameTextBox.Clear();
            passwordTextBox.Clear();
            emailTextBox.Clear();
            phoneTextBox.Clear();
            securityAnswerTextBox.Clear();
            roleComboBox.SelectedIndex = -1;
            specializationTextBox.Text = "General";
            licenseTextBox.Text = "N/A";
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            DestroyHandle();
        }
    }
}