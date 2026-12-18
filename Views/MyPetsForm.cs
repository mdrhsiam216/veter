using System;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class MyPetsForm : Form
    {
        private readonly PetController petController = new PetController();
        private int selectedPetId;

        public MyPetsForm()
        {
            InitializeComponent();
            FormUiHelper.ConfigureGrid(petsGrid);
            FormUiHelper.StyleTealButton(addButton);
            FormUiHelper.StyleTealButton(updateButton);
            FormUiHelper.StyleTealButton(clearButton);
            FormUiHelper.StyleTealButton(backButton);
        }

        private void MyPetsForm_Load(object sender, EventArgs e)
        {
            genderCombo.Items.AddRange(new object[] { "Male", "Female" });
            genderCombo.SelectedIndex = 0;
            LoadPets();
        }

        private void LoadPets()
        {
            petsGrid.DataSource = null;
            petsGrid.DataSource = petController.GetByOwnerId(Cookie.UserId);
        }

        private void petsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Pet pet = petsGrid.Rows[e.RowIndex].DataBoundItem as Pet;
            if (pet == null) return;
            selectedPetId = pet.Id;
            nameField.Text = pet.Name;
            petTypeField.Text = pet.PetType;
            breedField.Text = pet.Breed;
            ageField.Text = pet.Age.ToString();
            genderCombo.Text = pet.Gender;
        }

        private bool TryBuildPet(int id, out Pet pet)
        {
            pet = null;
            int age;
            if (!int.TryParse(ageField.Text.Trim(), out age) || age < 0 || age > 100)
            {
                MessageBox.Show(this, "Age must be between 0 and 100.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            pet = new Pet
            {
                Id = id,
                Name = nameField.Text.Trim(),
                PetType = petTypeField.Text.Trim(),
                Breed = breedField.Text.Trim(),
                Age = age,
                Gender = genderCombo.Text,
                OwnerId = Cookie.UserId
            };
            return true;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            Pet pet;
            if (!TryBuildPet(0, out pet))
                return;
            try
            {
                petController.Add(pet);
                MessageBox.Show("Pet added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add pet: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedPetId <= 0)
            {
                MessageBox.Show("Select a pet to update.");
                return;
            }
            Pet pet;
            if (!TryBuildPet(selectedPetId, out pet))
                return;
            try
            {
                petController.Update(pet);
                MessageBox.Show("Pet updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update pet: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedPetId = 0;
            nameField.Clear();
            petTypeField.Clear();
            breedField.Clear();
            ageField.Clear();
            genderCombo.SelectedIndex = 0;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new PetOwnerDashboard().Show();
            DestroyHandle();
        }
    }
}