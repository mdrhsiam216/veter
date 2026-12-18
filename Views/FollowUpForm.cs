using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class FollowUpForm : Form
    {
        private readonly FollowUpController followUpController = new FollowUpController();
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private Veterinarian currentVet;
        private int selectedRecordId;

        public FollowUpForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(followUpGrid);
            FormUiHelper.StyleTealButton(loadPendingButton);
            FormUiHelper.StyleTealButton(loadByPetButton);
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void FollowUpForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            followUpDatePicker.Value = DateTime.Today.AddDays(7);
            if (currentVet == null)
            {
                MessageBox.Show("Veterinarian profile not found.");
                updateButton.Enabled = false;
                loadPendingButton.Enabled = false;
                loadByPetButton.Enabled = false;
                return;
            }
            LoadPending();
        }

        private void LoadPending()
        {
            followUpGrid.DataSource = null;
            if (currentVet == null)
                return;
            followUpGrid.DataSource = followUpController.GetPendingFollowUpsByDoctor(currentVet.DoctorId);
        }

        private void loadPendingButton_Click(object sender, EventArgs e)
        {
            LoadPending();
        }

        private void loadByPetButton_Click(object sender, EventArgs e)
        {
            if (currentVet == null)
                return;

            int petId;
            if (!int.TryParse(petIdSearchField.Text.Trim(), out petId) || petId <= 0)
            {
                MessageBox.Show(this, "Pet Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            followUpGrid.DataSource = null;
            followUpGrid.DataSource = followUpController.GetByPetIdForDoctor(petId, currentVet.DoctorId);
        }

        private void followUpGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MedicalRecord record = followUpGrid.Rows[e.RowIndex].DataBoundItem as MedicalRecord;
            if (record == null) return;
            if (currentVet != null && record.DoctorId != currentVet.DoctorId)
            {
                MessageBox.Show("That record belongs to another doctor.");
                return;
            }
            selectedRecordId = record.Id;
            recordIdField.Text = record.Id.ToString();
            petIdField.Text = record.PetId.ToString();
            treatmentField.Text = record.TreatmentDetails;
            if (record.FollowUpDate == DateTime.MinValue) followUpDatePicker.Value = DateTime.Today; else followUpDatePicker.Value = record.FollowUpDate;
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (currentVet == null)
                return;
            if (selectedRecordId <= 0)
            {
                MessageBox.Show("Select a follow-up record first.");
                return;
            }
            try
            {
                MedicalRecord existing = medicalRecordController.GetById(selectedRecordId);
                if (existing == null)
                {
                    MessageBox.Show("Record not found.");
                    return;
                }
                if (existing.DoctorId != currentVet.DoctorId)
                {
                    MessageBox.Show("You can only update your own follow-up records.");
                    return;
                }
                existing.FollowUpDate = followUpDatePicker.Value.Date;
                existing.TreatmentDetails = treatmentField.Text.Trim();
                medicalRecordController.Update(existing);
                MessageBox.Show("Follow-up updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPending();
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
