using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class OwnerMedicalHistoryForm : Form
    {
        private readonly PetController petController = new PetController();
        private readonly MedicalRecordController medicalRecordController = new MedicalRecordController();

        public OwnerMedicalHistoryForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(historyGrid);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void OwnerMedicalHistoryForm_Load(object sender, System.EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            List<MedicalRecord> allRecords = new List<MedicalRecord>();
            List<Pet> pets = petController.GetByOwnerId(Cookie.UserId);
            foreach (Pet pet in pets)
            {
                allRecords.AddRange(medicalRecordController.GetByPetId(pet.Id));
            }
            historyGrid.DataSource = null;
            historyGrid.DataSource = allRecords;
        }

        private void backButton_Click(object sender, System.EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}