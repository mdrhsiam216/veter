using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class ManageVeterinariansForm : Form
    {
        private readonly VeterinarianController vetController = new VeterinarianController();
        private readonly UserController userController = new UserController();
        private int selectedDoctorId;

        public ManageVeterinariansForm()
        {
            InitializeComponent();
        }

        private void ManageVeterinariansForm_Load(object sender, EventArgs e)
        {
            FormUiHelper.ConfigureGrid(vetsGrid);
            createSpecializationTextBox.Text = "General";
            createLicenseTextBox.Text = "N/A";
            LoadVets();
            LoadVetUsersWithoutRecord();
            newVetUserCombo.SelectedIndexChanged += newVetUserCombo_SelectedIndexChanged;
        }

        private void newVetUserCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            createSpecializationTextBox.Text = "General";
            createLicenseTextBox.Text = "N/A";
        }

        private void LoadVets()
        {
            List<Veterinarian> vets = vetController.GetAll();
            vetsGrid.DataSource = null;
            vetsGrid.AutoGenerateColumns = true;
            vetsGrid.DataSource = vets;
            if (vetsGrid.Columns["Password"] != null)
                vetsGrid.Columns["Password"].Visible = false;
            if (vetsGrid.Columns["SecurityAnswer"] != null)
                vetsGrid.Columns["SecurityAnswer"].Visible = false;
        }

        private void LoadVetUsersWithoutRecord()
        {
            newVetUserCombo.DataSource = null;
            List<User> vetUsers = userController.GetUsersByRole("Veterinarian");
            List<User> withoutRecord = new List<User>();
            foreach (User u in vetUsers)
            {
                if (vetController.GetByUserId(u.UserId) == null)
                    withoutRecord.Add(u);
            }
            newVetUserCombo.DisplayMember = "Name";
            newVetUserCombo.ValueMember = "UserId";
            newVetUserCombo.DataSource = withoutRecord;
        }

        private void vetsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (vetsGrid.SelectedRows.Count == 0)
                return;
            Veterinarian v = vetsGrid.SelectedRows[0].DataBoundItem as Veterinarian;
            if (v == null)
                return;
            selectedDoctorId = v.DoctorId;
            doctorIdLabelValue.Text = v.DoctorId.ToString();
            userIdLabelValue.Text = v.UserId.ToString();
            vetNameLabelValue.Text = v.Name;
            specializationTextBox.Text = v.Specialization;
            licenseTextBox.Text = v.LicenseNumber;
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedDoctorId <= 0)
            {
                MessageBox.Show("Select a veterinarian from the grid.");
                return;
            }
            if (string.IsNullOrWhiteSpace(specializationTextBox.Text))
            {
                MessageBox.Show("Specialization is required.");
                return;
            }
            try
            {
                Veterinarian v = vetController.GetById(selectedDoctorId);
                if (v == null)
                {
                    MessageBox.Show("Veterinarian not found.");
                    return;
                }
                v.Specialization = specializationTextBox.Text.Trim();
                v.LicenseNumber = licenseTextBox.Text.Trim();
                vetController.Update(v);
                MessageBox.Show("Veterinarian updated.");
                LoadVets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void createVetRecordButton_Click(object sender, EventArgs e)
        {
            if (newVetUserCombo.SelectedItem == null)
            {
                MessageBox.Show("Select a user with Veterinarian role.");
                return;
            }
            User u = newVetUserCombo.SelectedItem as User;
            if (u == null)
                return;

            string specialization = createSpecializationTextBox.Text.Trim();
            string license = createLicenseTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(specialization))
                specialization = "General";
            if (string.IsNullOrWhiteSpace(license))
                license = "N/A";

            try
            {
                if (vetController.GetByUserId(u.UserId) != null)
                {
                    MessageBox.Show("That user already has a veterinarian record.");
                    return;
                }

                Veterinarian v = new Veterinarian();
                v.UserId = u.UserId;
                v.Specialization = specialization;
                v.LicenseNumber = license;
                vetController.Add(v);
                MessageBox.Show("Veterinarian record created.");
                createSpecializationTextBox.Text = "General";
                createLicenseTextBox.Text = "N/A";
                LoadVets();
                LoadVetUsersWithoutRecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Create failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            DestroyHandle();
        }
    }
}
