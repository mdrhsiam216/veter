using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class RequestAppointmentForm : Form
    {
        private readonly AppointmentController appointmentController = new AppointmentController();
        private readonly PetController petController = new PetController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();

        public RequestAppointmentForm()
        {
            InitializeComponent();
            FormUiHelper.StyleTealButton(submitButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void RequestAppointmentForm_Load(object sender, EventArgs e)
        {
            List<Pet> pets = petController.GetByOwnerId(Cookie.UserId);
            petCombo.DisplayMember = "Name";
            petCombo.ValueMember = "Id";
            petCombo.DataSource = pets;

            List<Veterinarian> vets = veterinarianController.GetAll();
            doctorCombo.DisplayMember = "Name";
            doctorCombo.ValueMember = "DoctorId";
            doctorCombo.DataSource = vets;

            appointmentDatePicker.Value = DateTime.Today;
            timeField.Text = "10:00 AM";
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            int petId = 0;
            int doctorId = 0;
            try { petId = (int)petCombo.SelectedValue; } catch { int.TryParse(petCombo.SelectedValue?.ToString(), out petId); }
            try { doctorId = (int)doctorCombo.SelectedValue; } catch { int.TryParse(doctorCombo.SelectedValue?.ToString(), out doctorId); }
            if (petId <= 0 || doctorId <= 0)
            {
                MessageBox.Show("Select a pet and doctor.");
                return;
            }

            string normalizedTime = timeField.Text.Trim();
            if (string.IsNullOrEmpty(normalizedTime))
            {
                MessageBox.Show("Enter a valid appointment time (e.g. 10:00 AM).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime parsedTime;
            if (DateTime.TryParse(normalizedTime, out parsedTime))
                normalizedTime = parsedTime.ToString("h:mm tt");

            DateTime appointmentDate = appointmentDatePicker.Value.Date;
            if (appointmentDate < DateTime.Today)
            {
                MessageBox.Show("Appointment date cannot be in the past.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Appointment appt = new Appointment
                {
                    PetId = petId,
                    DoctorId = doctorId,
                    AppointmentDate = appointmentDate,
                    AppointmentTime = normalizedTime,
                    Status = "Pending"
                };
                appointmentController.Add(appt);
                MessageBox.Show("Appointment request submitted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new PetOwnerDashboard().Show();
            DestroyHandle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit request: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}