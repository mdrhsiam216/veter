using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class OwnerPrescriptionsForm : Form
    {
        private readonly PetController petController = new PetController();
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();
        private readonly PrescriptionController prescriptionController = new PrescriptionController();

        public OwnerPrescriptionsForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(prescriptionsGrid);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void OwnerPrescriptionsForm_Load(object sender, System.EventArgs e)
        {
            LoadPrescriptions();
        }

        private void LoadPrescriptions()
        {
            List<Prescription> all = new List<Prescription>();
            foreach (Pet pet in petController.GetByOwnerId(Cookie.UserId))
            {
                foreach (MedicalRecord record in medicalRecordController.GetByPetId(pet.Id))
                {
                    all.AddRange(prescriptionController.GetByRecordId(record.Id));
                }
            }
            prescriptionsGrid.DataSource = null;
            prescriptionsGrid.DataSource = all;
        }

        private void backButton_Click(object sender, System.EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}