using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class HealthCheckupForm : Form
    {
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly AppointmentController appointmentController = new AppointmentController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private Veterinarian currentVet;
        private readonly int presetAppointmentId;
        private readonly int presetPetId;
        private bool savedThisSession;

        public HealthCheckupForm()
        {
            InitializeComponent();
            FormUiHelper.StyleTealButton(saveButton);
            FormUiHelper.StyleTealButton(completeAppointmentButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        public HealthCheckupForm(int appointmentId, int petId) : this()
        {
            presetAppointmentId = appointmentId;
            presetPetId = petId;
        }

        private void HealthCheckupForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            visitDatePicker.Value = DateTime.Today;
            followUpDatePicker.Value = DateTime.Today.AddDays(7);
            if (presetAppointmentId > 0)
                appointmentIdField.Text = presetAppointmentId.ToString();
            if (presetPetId > 0)
                petIdField.Text = presetPetId.ToString();
            if (currentVet != null)
                doctorIdField.Text = currentVet.DoctorId.ToString();
            doctorIdField.ReadOnly = true;
        }

        private bool TryValidateAppointment(out int appointmentId, out int petId)
        {
            appointmentId = 0;
            petId = 0;
            if (currentVet == null)
            {
                MessageBox.Show(this, "Doctor profile not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!int.TryParse(appointmentIdField.Text.Trim(), out appointmentId) || appointmentId <= 0)
            {
                MessageBox.Show(this, "Appointment Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(petIdField.Text.Trim(), out petId) || petId <= 0)
            {
                MessageBox.Show(this, "Pet Id must be a positive number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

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
            return true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            int appointmentId;
            int petId;
            if (!TryValidateAppointment(out appointmentId, out petId))
                return;

            if (savedThisSession || medicalRecordController.ExistsForAppointment(appointmentId))
            {
                MessageBox.Show(this, "A medical record already exists for this appointment.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MedicalRecord record = new MedicalRecord
                {
                    AppointmentId = appointmentId,
                    PetId = petId,
                    DoctorId = currentVet.DoctorId,
                    Diagnosis = diagnosisField.Text.Trim(),
                    TreatmentDetails = treatmentField.Text.Trim(),
                    VisitDate = visitDatePicker.Value.Date,
                    FollowUpDate = followUpDatePicker.Value.Date,
                    Status = "Active"
                };
                medicalRecordController.Add(record);
                savedThisSession = true;

                appointmentController.UpdateStatus(appointmentId, "Completed");
                MessageBox.Show("Medical record saved and appointment completed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void completeAppointmentButton_Click(object sender, EventArgs e)
        {
            int appointmentId;
            int petId;
            if (!TryValidateAppointment(out appointmentId, out petId))
                return;

            try
            {
                appointmentController.UpdateStatus(appointmentId, "Completed");
                MessageBox.Show("Appointment marked Completed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update appointment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}