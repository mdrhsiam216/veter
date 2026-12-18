using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class ReceptionistFollowUpForm : Form
    {
        private readonly FollowUpController followUpController = new FollowUpController();
        private readonly AppointmentController appointmentController = new AppointmentController();

        public ReceptionistFollowUpForm()
        {
            InitializeComponent();
        }

        private void ReceptionistFollowUpForm_Load(object sender, EventArgs e)
        {
            FormUiHelper.ConfigureGrid(followUpGrid);
            LoadFollowUps();
            timeTextBox.Text = "10:00 AM";
            statusTextBox.Text = "Pending";
            statusTextBox.ReadOnly = true;
        }

        private void LoadFollowUps()
        {
            List<MedicalRecord> records = followUpController.GetPendingFollowUps();
            followUpGrid.DataSource = null;
            followUpGrid.AutoGenerateColumns = true;
            followUpGrid.DataSource = records;
        }

        private void followUpGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (followUpGrid.SelectedRows.Count == 0)
                return;
            MedicalRecord r = followUpGrid.SelectedRows[0].DataBoundItem as MedicalRecord;
            if (r == null)
                return;
            petIdLabelValue.Text = r.PetId.ToString();
            doctorIdLabelValue.Text = r.DoctorId.ToString();
            if (r.FollowUpDate != DateTime.MinValue)
                if (r.FollowUpDate == DateTime.MinValue) appointmentDatePicker.Value = DateTime.Today; else appointmentDatePicker.Value = r.FollowUpDate;
        }

        private void createAppointmentButton_Click(object sender, EventArgs e)
        {
            if (followUpGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a follow-up record.");
                return;
            }
            MedicalRecord r = followUpGrid.SelectedRows[0].DataBoundItem as MedicalRecord;
            if (r == null)
                return;

            string normalizedTime = timeTextBox.Text.Trim();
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
                Appointment a = new Appointment();
                a.PetId = r.PetId;
                a.DoctorId = r.DoctorId;
                a.AppointmentDate = appointmentDate;
                a.AppointmentTime = normalizedTime;
                a.Status = "Pending";
                appointmentController.Add(a);
                followUpController.MarkFollowUpBooked(r.Id);
                MessageBox.Show("Follow-up appointment created.");
                LoadFollowUps();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create appointment: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new ReceptionistDashboard().Show();
            DestroyHandle();
        }
    }
}