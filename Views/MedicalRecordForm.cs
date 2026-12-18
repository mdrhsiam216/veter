using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class MedicalRecordForm : Form
    {
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private readonly AppointmentController appointmentController = new AppointmentController();
        private Veterinarian currentVet;
        private int selectedRecordId;

        public MedicalRecordForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(recordsGrid);
            FormUiHelper.StyleTealButton(searchButton);
            FormUiHelper.StyleTealButton(addButton);
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(cancelButton);
            FormUiHelper.StyleTealButton(prescriptionsButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void MedicalRecordForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            visitDatePicker.Value = DateTime.Today;
            followUpDatePicker.Value = DateTime.Today.AddDays(7);
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Items.Clear();
            statusCombo.Items.AddRange(new object[] { "Active", "Cancelled", "FollowUpBooked" });
            statusCombo.SelectedIndex = 0;
            if (currentVet != null)
                doctorIdField.Text = currentVet.DoctorId.ToString();
            doctorIdField.ReadOnly = true;
            LoadRecords();
        }

        private void LoadRecords(string keyword = null)
        {
            recordsGrid.DataSource = null;
            if (currentVet == null)
                return;

            if (string.IsNullOrWhiteSpace(keyword))
                recordsGrid.DataSource = medicalRecordController.GetByDoctorId(currentVet.DoctorId);
            else
                recordsGrid.DataSource = medicalRecordController.SearchByDoctor(currentVet.DoctorId, keyword.Trim());
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            LoadRecords(searchField.Text);
        }

        private void recordsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MedicalRecord record = recordsGrid.Rows[e.RowIndex].DataBoundItem as MedicalRecord;
            if (record == null) return;
            selectedRecordId = record.Id;
            recordIdField.Text = record.Id.ToString();
            petIdField.Text = record.PetId.ToString();
            appointmentIdField.Text = record.AppointmentId > 0 ? record.AppointmentId.ToString() : string.Empty;
            diagnosisField.Text = record.Diagnosis;
            treatmentField.Text = record.TreatmentDetails;
            if (record.VisitDate == DateTime.MinValue) visitDatePicker.Value = DateTime.Today; else visitDatePicker.Value = record.VisitDate;
            if (record.FollowUpDate == DateTime.MinValue) followUpDatePicker.Value = DateTime.Today; else followUpDatePicker.Value = record.FollowUpDate;
            if (!string.IsNullOrEmpty(record.Status) && statusCombo.Items.Contains(record.Status))
                statusCombo.SelectedItem = record.Status;
            else
                statusCombo.SelectedIndex = 0;
        }

        private bool TryBuildRecord(int id, out MedicalRecord record)
        {
            record = null;
            int petId;
            if (!int.TryParse(petIdField.Text.Trim(), out petId) || petId <= 0)
            {
                MessageBox.Show(this, "Pet Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int appointmentId = 0;
            string appointmentText = appointmentIdField.Text.Trim();
            if (!string.IsNullOrEmpty(appointmentText) && (!int.TryParse(appointmentText, out appointmentId) || appointmentId < 0))
            {
                MessageBox.Show(this, "Appointment Id must be blank or a non-negative number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (currentVet == null)
            {
                MessageBox.Show(this, "Doctor profile not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (appointmentId > 0)
            {
                Appointment appt = appointmentController.GetById(appointmentId);
                if (appt == null)
                {
                    MessageBox.Show(this, "Appointment not found.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (appt.PetId != petId)
                {
                    MessageBox.Show(this, "Appointment does not belong to this pet.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (appt.DoctorId != currentVet.DoctorId)
                {
                    MessageBox.Show(this, "Appointment does not belong to this doctor.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            record = new MedicalRecord
            {
                Id = id,
                PetId = petId,
                DoctorId = currentVet.DoctorId,
                AppointmentId = appointmentId,
                Diagnosis = diagnosisField.Text.Trim(),
                TreatmentDetails = treatmentField.Text.Trim(),
                VisitDate = visitDatePicker.Value.Date,
                FollowUpDate = followUpDatePicker.Value.Date,
                Status = statusCombo.SelectedItem != null ? statusCombo.SelectedItem.ToString() : "Active"
            };
            return true;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            MedicalRecord record;
            if (!TryBuildRecord(0, out record))
                return;
            try
            {
                medicalRecordController.Add(record);
                MessageBox.Show("Record added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedRecordId <= 0)
            {
                MessageBox.Show("Select a record first.");
                return;
            }
            MedicalRecord record;
            if (!TryBuildRecord(selectedRecordId, out record))
                return;
            try
            {
                medicalRecordController.Update(record);
                MessageBox.Show("Record updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            if (selectedRecordId <= 0)
            {
                MessageBox.Show("Select a record first.");
                return;
            }
            if (MessageBox.Show("Soft-cancel this record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                medicalRecordController.SoftCancel(selectedRecordId);
                MessageBox.Show("Record cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cancel failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void prescriptionsButton_Click(object sender, EventArgs e)
        {
            if (selectedRecordId <= 0)
            {
                MessageBox.Show("Select a medical record first.");
                return;
            }
            new PrescriptionForm(selectedRecordId).Show();
            DestroyHandle();
        }

        private void ClearForm()
        {
            selectedRecordId = 0;
            recordIdField.Clear();
            petIdField.Clear();
            appointmentIdField.Clear();
            diagnosisField.Clear();
            treatmentField.Clear();
            visitDatePicker.Value = DateTime.Today;
            followUpDatePicker.Value = DateTime.Today.AddDays(7);
            statusCombo.SelectedIndex = 0;
            if (currentVet != null)
                doctorIdField.Text = currentVet.DoctorId.ToString();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}
