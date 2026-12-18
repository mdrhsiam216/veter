using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class AdminReportsForm : Form
    {
        private readonly UserController userController = new UserController();
        private readonly PetController petController = new PetController();
        private readonly AppointmentController appointmentController = new AppointmentController();
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly PaymentController paymentController = new PaymentController();

        public AdminReportsForm()
        {
            InitializeComponent();
        }

        private void AdminReportsForm_Load(object sender, EventArgs e)
        {
            FormUiHelper.ConfigureGrid(usersGrid);
            FormUiHelper.ConfigureGrid(petsGrid);
            FormUiHelper.ConfigureGrid(appointmentsGrid);

            List<User> users = userController.GetAllUsers();
            List<Pet> pets = petController.GetAll();
            List<Appointment> appointments = appointmentController.GetAll();
            List<MedicalRecord> records = medicalRecordController.GetAll();
            List<Payment> payments = paymentController.GetAll();

            totalUsersLabel.Text = "Total Users: " + users.Count;
            totalPetsLabel.Text = "Total Pets: " + pets.Count;
            totalAppointmentsLabel.Text = "Total Appointments: " + appointments.Count;
            totalRecordsLabel.Text = "Total Medical Records: " + records.Count;
            totalPaymentsLabel.Text = "Total Payments: " + payments.Count;

            usersGrid.DataSource = users;
            if (usersGrid.Columns["Password"] != null)
                usersGrid.Columns["Password"].Visible = false;
            if (usersGrid.Columns["SecurityAnswer"] != null)
                usersGrid.Columns["SecurityAnswer"].Visible = false;

            petsGrid.DataSource = pets;
            appointmentsGrid.DataSource = appointments;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            DestroyHandle();
        }
    }
}