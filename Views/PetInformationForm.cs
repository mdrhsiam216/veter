using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PetInformationForm : Form
    {
        private readonly PetController petController = new PetController();
        private readonly UserController userController = new UserController();

        public PetInformationForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(resultsGrid);
            FormUiHelper.StyleTealButton(searchButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void PetInformationForm_Load(object sender, EventArgs e)
        {
            ownerPhoneInfo.Visible = false;
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string keyword = searchField.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                resultsGrid.DataSource = null;
                ClearOwnerInfo();
                MessageBox.Show("Enter a pet ID or name to search.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Pet> pets = petController.SearchByNameOrId(keyword);
            resultsGrid.DataSource = null;
            resultsGrid.DataSource = pets;
            ClearOwnerInfo();
        }

        private void resultsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Pet pet = resultsGrid.Rows[e.RowIndex].DataBoundItem as Pet;
            if (pet == null) return;
            petIdInfo.Text = "Pet Id: " + pet.Id;
            petNameInfo.Text = "Name: " + pet.Name;
            petTypeInfo.Text = "Type: " + pet.PetType;
            breedInfo.Text = "Breed: " + pet.Breed;
            ageInfo.Text = "Age: " + pet.Age;
            genderInfo.Text = "Gender: " + pet.Gender;

            User owner = userController.GetUserById(pet.OwnerId);
            if (owner != null)
                ownerNameInfo.Text = "Owner: " + owner.Name;
            else
                ownerNameInfo.Text = "Owner: N/A";
        }

        private void ClearOwnerInfo()
        {
            petIdInfo.Text = "";
            petNameInfo.Text = "";
            petTypeInfo.Text = "";
            breedInfo.Text = "";
            ageInfo.Text = "";
            genderInfo.Text = "";
            ownerNameInfo.Text = "";
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new VeterinarianDashboard().Show();
            DestroyHandle();
        }
    }
}