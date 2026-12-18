using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class AppointmentCreateForm : Form
    {
        private readonly AppointmentController appointmentController = new AppointmentController();
        private readonly PetController petController = new PetController();
        private readonly VeterinarianController vetController = new VeterinarianController();

        private class IdDisplayItem
        {
            public int Id { get; set; }
            public string Display { get; set; }
            public override string ToString()
            {
                return Display;
            }
        }

        public AppointmentCreateForm()
        {
            InitializeComponent();
        }

        private void AppointmentCreateForm_Load(object sender, EventArgs e)
        {
            statusTextBox.Text = "Pending";
            statusTextBox.ReadOnly = true;
            datePicker.Value = DateTime.Today;
            timeTextBox.Text = "10:00 AM";
            LoadCombos();
        }

        private void LoadCombos()
        {
            List<IdDisplayItem> pets = new List<IdDisplayItem>();
            foreach (Pet p in petController.GetAll())
            {
                pets.Add(new IdDisplayItem { Id = p.Id, Display = p.Id + " - " + p.Name });
            }
            petComboBox.DataSource = pets;

            List<IdDisplayItem> vets = new List<IdDisplayItem>();
            foreach (Veterinarian v in vetController.GetAll())
            {
                vets.Add(new IdDisplayItem { Id = v.DoctorId, Display = v.DoctorId + " - Dr. " + v.Name });
            }
            doctorComboBox.DataSource = vets;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            IdDisplayItem petItem = petComboBox.SelectedItem as IdDisplayItem;
            IdDisplayItem docItem = doctorComboBox.SelectedItem as IdDisplayItem;
            if (petItem == null || docItem == null)
            {
                MessageBox.Show("Select pet and doctor.");
                return;
            }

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

            DateTime appointmentDate = datePicker.Value.Date;
            if (appointmentDate < DateTime.Today)
            {
                MessageBox.Show("Appointment date cannot be in the past.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Appointment a = new Appointment();
                a.PetId = petItem.Id;
                a.DoctorId = docItem.Id;
                a.AppointmentDate = appointmentDate;
                a.AppointmentTime = normalizedTime;
                a.Status = "Pending";
                appointmentController.Add(a);
                MessageBox.Show("Appointment created.");
                timeTextBox.Text = "10:00 AM";
                datePicker.Value = DateTime.Today;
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