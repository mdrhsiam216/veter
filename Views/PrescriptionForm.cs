using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PrescriptionForm : Form
    {
        private readonly PrescriptionController prescriptionController = new PrescriptionController();
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private readonly int presetRecordId;
        private int selectedPrescriptionId;
        private Veterinarian currentVet;

        public PrescriptionForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(prescriptionsGrid);
            FormUiHelper.StyleTealButton(addButton);
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(cancelRxButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        public PrescriptionForm(int recordId) : this()
        {
            presetRecordId = recordId;
        }

        private void PrescriptionForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            prescriptionDatePicker.Value = DateTime.Today;
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Items.Clear();
            statusCombo.Items.AddRange(new object[] { "Active", "Cancelled" });
            statusCombo.SelectedIndex = 0;
            if (presetRecordId > 0)
                recordIdField.Text = presetRecordId.ToString();
            LoadPrescriptions();
        }

        private void LoadPrescriptions()
        {
            prescriptionsGrid.DataSource = null;
            if (presetRecordId > 0)
                prescriptionsGrid.DataSource = prescriptionController.GetByRecordId(presetRecordId);
            else if (currentVet != null)
                prescriptionsGrid.DataSource = prescriptionController.GetByDoctorId(currentVet.DoctorId);
        }

        private void prescriptionsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Prescription rx = prescriptionsGrid.Rows[e.RowIndex].DataBoundItem as Prescription;
            if (rx == null) return;
            selectedPrescriptionId = rx.Id;
            recordIdField.Text = rx.RecordId.ToString();
            medicineField.Text = rx.MedicineName;
            dosageField.Text = rx.Dosage;
            instructionsField.Text = rx.Instructions;
            durationField.Text = rx.DurationDays.ToString();
            if (rx.PrescriptionDate == DateTime.MinValue) prescriptionDatePicker.Value = DateTime.Today; else prescriptionDatePicker.Value = rx.PrescriptionDate;
            if (!string.IsNullOrEmpty(rx.Status) && statusCombo.Items.Contains(rx.Status))
                statusCombo.SelectedItem = rx.Status;
            else
                statusCombo.SelectedIndex = 0;
        }

        private bool TryBuildPrescription(int id, out Prescription prescription)
        {
            prescription = null;
            int recordId;
            if (!int.TryParse(recordIdField.Text.Trim(), out recordId) || recordId <= 0)
            {
                MessageBox.Show(this, "Record Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int durationDays;
            if (!int.TryParse(durationField.Text.Trim(), out durationDays) || durationDays <= 0)
            {
                MessageBox.Show(this, "Duration (days) must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (currentVet == null)
            {
                MessageBox.Show(this, "Doctor profile not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MedicalRecord record = medicalRecordController.GetById(recordId);
            if (record == null)
            {
                MessageBox.Show(this, "Medical record not found.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (record.DoctorId != currentVet.DoctorId)
            {
                MessageBox.Show(this, "This medical record does not belong to your profile.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            prescription = new Prescription
            {
                Id = id,
                RecordId = recordId,
                MedicineName = medicineField.Text.Trim(),
                Dosage = dosageField.Text.Trim(),
                Instructions = instructionsField.Text.Trim(),
                DurationDays = durationDays,
                PrescriptionDate = prescriptionDatePicker.Value.Date,
                Status = statusCombo.SelectedItem != null ? statusCombo.SelectedItem.ToString() : "Active"
            };
            return true;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            Prescription prescription;
            if (!TryBuildPrescription(0, out prescription))
                return;
            try
            {
                prescriptionController.Add(prescription);
                MessageBox.Show("Prescription added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPrescriptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionId <= 0)
            {
                MessageBox.Show("Select a prescription first.");
                return;
            }
            Prescription prescription;
            if (!TryBuildPrescription(selectedPrescriptionId, out prescription))
                return;
            try
            {
                prescriptionController.Update(prescription);
                MessageBox.Show("Prescription updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPrescriptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelRxButton_Click(object sender, EventArgs e)
        {
            if (selectedPrescriptionId <= 0)
            {
                MessageBox.Show("Select a prescription first.");
                return;
            }
            try
            {
                prescriptionController.Cancel(selectedPrescriptionId);
                MessageBox.Show("Prescription cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPrescriptions();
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