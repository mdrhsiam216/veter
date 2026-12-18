using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class MyAppointmentsForm : Form
    {
        private readonly AppointmentController appointmentController = new AppointmentController();
        private readonly VeterinarianController veterinarianController = new VeterinarianController();
        private Veterinarian currentVet;
        private int selectedAppointmentId;

        public MyAppointmentsForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(appointmentsGrid);
            FormUiHelper.StyleTealButton(updateStatusButton);
            FormUiHelper.StyleTealButton(healthCheckupButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void MyAppointmentsForm_Load(object sender, EventArgs e)
        {
            currentVet = veterinarianController.GetByUserId(Cookie.UserId);
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Items.Clear();
            statusCombo.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            statusCombo.SelectedIndex = 0;
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            if (currentVet == null) return;
            appointmentsGrid.DataSource = null;
            appointmentsGrid.DataSource = appointmentController.GetByDoctorId(currentVet.DoctorId);
        }

        private void appointmentsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Appointment appt = appointmentsGrid.Rows[e.RowIndex].DataBoundItem as Appointment;
            if (appt == null) return;
            selectedAppointmentId = appt.Id;
            string status = appt.Status ?? string.Empty;
            if (statusCombo.Items.Contains(status))
                statusCombo.SelectedItem = status;
            else
                statusCombo.SelectedIndex = 0;
        }

        private void updateStatusButton_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId <= 0)
            {
                MessageBox.Show("Select an appointment first.");
                return;
            }
            if (statusCombo.SelectedItem == null)
            {
                MessageBox.Show("Select a status.");
                return;
            }
            try
            {
                string status = statusCombo.SelectedItem.ToString();
                appointmentController.UpdateStatus(selectedAppointmentId, status);
                MessageBox.Show("Status updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void healthCheckupButton_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId <= 0)
            {
                MessageBox.Show("Select an appointment first.");
                return;
            }
            Appointment appt = appointmentController.GetById(selectedAppointmentId);
            if (appt == null)
            {
                MessageBox.Show("Appointment not found.");
                return;
            }
            new HealthCheckupForm(appt.Id, appt.PetId).Show();
            DestroyHandle();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}