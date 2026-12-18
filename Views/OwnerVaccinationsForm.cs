using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class OwnerVaccinationsForm : Form
    {
        private readonly PetController petController = new PetController();
        private readonly VaccinationController vaccinationController = new VaccinationController();

        public OwnerVaccinationsForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(vaccinationsGrid);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void OwnerVaccinationsForm_Load(object sender, System.EventArgs e)
        {
            LoadVaccinations();
        }

        private void LoadVaccinations()
        {
            List<VaccinationRecord> all = new List<VaccinationRecord>();
            foreach (Pet pet in petController.GetByOwnerId(Cookie.UserId))
            {
                all.AddRange(vaccinationController.GetByPetId(pet.Id));
            }
            vaccinationsGrid.DataSource = null;
            vaccinationsGrid.DataSource = all;
        }

        private void backButton_Click(object sender, System.EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}