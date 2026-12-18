using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class VeterinarianDashboard : Form
    {
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private readonly AppointmentController appointmentController = new AppointmentController();
        private Veterinarian currentVet;

        public VeterinarianDashboard()
        {
            InitializeComponent();
        }

        private void VeterinarianDashboard_Load(object sender, EventArgs e)
        {
            StyleButtons();
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            if (currentVet == null)
            {
                MessageBox.Show("Veterinarian profile not found for this user.");
                doctorNameLabel.Text = "Doctor: (not found)";
                doctorIdLabel.Text = "Doctor ID: —";
                specializationLabel.Text = "Specialization: —";
                totalAppointmentsLabel.Text = "Total Appointments: 0";
                pendingAppointmentsLabel.Text = "Pending: 0";
                completedAppointmentsLabel.Text = "In Progress: 0" + Environment.NewLine + "Completed: 0";
                completedAppointmentsLabel.AutoSize = true;
                SetMenuEnabled(false);
                return;
            }

            doctorNameLabel.Text = "Doctor: " + currentVet.Name;
            doctorIdLabel.Text = "Doctor ID: " + currentVet.DoctorId;
            specializationLabel.Text = "Specialization: " + currentVet.Specialization;

            List<Appointment> appointments = appointmentController.GetByDoctorId(currentVet.DoctorId);
            int total = appointments.Count;
            int pending = 0;
            int inProgress = 0;
            int completed = 0;
            foreach (Appointment a in appointments)
            {
                string status = (a.Status ?? "").ToLower().Replace(" ", "");
                if (status == "pending")
                    pending++;
                else if (status == "inprogress")
                    inProgress++;
                else if (status == "completed")
                    completed++;
            }
            totalAppointmentsLabel.Text = "Total Appointments: " + total;
            pendingAppointmentsLabel.Text = "Pending: " + pending;
            completedAppointmentsLabel.AutoSize = true;
            completedAppointmentsLabel.Text = "In Progress: " + inProgress + Environment.NewLine + "Completed: " + completed;
            SetMenuEnabled(true);
        }

        private void SetMenuEnabled(bool enabled)
        {
            foreach (Control c in menuPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2GradientButton b = c as Guna.UI2.WinForms.Guna2GradientButton;
                if (b != null && b != logoutButton)
                    b.Enabled = enabled;
            }
        }

        private void StyleButtons()
        {
            foreach (Control c in menuPanel.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2GradientButton b)
                    FormUiHelper.StyleTealButton(b);
            }
            FormUiHelper.StyleTealButton(logoutButton);
        }

        private void myProfileButton_Click(object sender, EventArgs e)
        {
            new VeterinarianProfileForm().Show();
            DestroyHandle();
        }

        private void myAppointmentsButton_Click(object sender, EventArgs e)
        {
            new MyAppointmentsForm().Show();
            DestroyHandle();
        }

        private void petInfoButton_Click(object sender, EventArgs e)
        {
            new PetInformationForm().Show();
            DestroyHandle();
        }

        private void healthCheckupButton_Click(object sender, EventArgs e)
        {
            new HealthCheckupForm().Show();
            DestroyHandle();
        }

        private void medicalRecordsButton_Click(object sender, EventArgs e)
        {
            new MedicalRecordForm().Show();
            DestroyHandle();
        }

        private void prescriptionsButton_Click(object sender, EventArgs e)
        {
            new PrescriptionForm().Show();
            DestroyHandle();
        }

        private void vaccinationsButton_Click(object sender, EventArgs e)
        {
            new VaccinationForm().Show();
            DestroyHandle();
        }

        private void followUpButton_Click(object sender, EventArgs e)
        {
            new FollowUpForm().Show();
            DestroyHandle();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            LoginModel.logout();
            new Login().Show();
            DestroyHandle();
        }
    }
}