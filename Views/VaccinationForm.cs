using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class VaccinationForm : Form
    {
        private readonly VaccinationController vaccinationController = new VaccinationController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private Veterinarian currentVet;
        private int selectedVaccinationId;

        public VaccinationForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(vaccinationsGrid);
            FormUiHelper.StyleTealButton(addButton);
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(cancelButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void VaccinationForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            vaccinationDatePicker.Value = DateTime.Today;
            nextDueDatePicker.Value = DateTime.Today.AddYears(1);
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Items.Clear();
            statusCombo.Items.AddRange(new object[] { "Active", "Cancelled" });
            statusCombo.SelectedIndex = 0;
            if (currentVet != null)
                doctorIdField.Text = currentVet.DoctorId.ToString();
            doctorIdField.ReadOnly = true;
            LoadVaccinations();
        }

        private void LoadVaccinations()
        {
            vaccinationsGrid.DataSource = null;
            if (currentVet != null)
                vaccinationsGrid.DataSource = vaccinationController.GetByDoctorId(currentVet.DoctorId);
        }

        private void vaccinationsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            VaccinationRecord record = vaccinationsGrid.Rows[e.RowIndex].DataBoundItem as VaccinationRecord;
            if (record == null) return;
            selectedVaccinationId = record.Id;
            petIdField.Text = record.PetId.ToString();
            vaccineField.Text = record.VaccineName;
            if (record.VaccinationDate == DateTime.MinValue) vaccinationDatePicker.Value = DateTime.Today; else vaccinationDatePicker.Value = record.VaccinationDate;
            if (record.NextDueDate == DateTime.MinValue) nextDueDatePicker.Value = DateTime.Today; else nextDueDatePicker.Value = record.NextDueDate;
            if (!string.IsNullOrEmpty(record.Status) && statusCombo.Items.Contains(record.Status))
                statusCombo.SelectedItem = record.Status;
            else
                statusCombo.SelectedIndex = 0;
        }

        private bool TryBuildRecord(int id, out VaccinationRecord record)
        {
            record = null;
            int petId;
            if (!int.TryParse(petIdField.Text.Trim(), out petId) || petId <= 0)
            {
                MessageBox.Show(this, "Pet Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (currentVet == null)
            {
                MessageBox.Show(this, "Doctor profile not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            record = new VaccinationRecord
            {
                Id = id,
                PetId = petId,
                DoctorId = currentVet.DoctorId,
                VaccineName = vaccineField.Text.Trim(),
                VaccinationDate = vaccinationDatePicker.Value.Date,
                NextDueDate = nextDueDatePicker.Value.Date,
                Status = statusCombo.SelectedItem != null ? statusCombo.SelectedItem.ToString() : "Active"
            };
            return true;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            VaccinationRecord record;
            if (!TryBuildRecord(0, out record))
                return;
            try
            {
                vaccinationController.Add(record);
                MessageBox.Show("Vaccination added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVaccinations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedVaccinationId <= 0)
            {
                MessageBox.Show("Select a vaccination record first.");
                return;
            }
            VaccinationRecord record;
            if (!TryBuildRecord(selectedVaccinationId, out record))
                return;
            try
            {
                vaccinationController.Update(record);
                MessageBox.Show("Vaccination updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVaccinations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            if (selectedVaccinationId <= 0)
            {
                MessageBox.Show("Select a vaccination record first.");
                return;
            }
            try
            {
                vaccinationController.Cancel(selectedVaccinationId);
                MessageBox.Show("Vaccination cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadVaccinations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cancel failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}