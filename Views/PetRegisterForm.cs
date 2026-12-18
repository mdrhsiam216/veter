using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PetRegisterForm : Form
    {
        private readonly PetController petController = new PetController();
        private readonly UserController userController = new UserController();

        public PetRegisterForm()
        {
            InitializeComponent();
        }

        private void PetRegisterForm_Load(object sender, EventArgs e)
        {
            genderComboBox.Items.AddRange(new object[] { "Male", "Female" });
            List<User> owners = userController.GetUsersByRole("PetOwner");
            ownerComboBox.DisplayMember = "Name";
            ownerComboBox.ValueMember = "UserId";
            ownerComboBox.DataSource = owners;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Pet name is required.");
                return;
            }
            if (ownerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select an owner.");
                return;
            }
            int age;
            if (!int.TryParse(ageTextBox.Text.Trim(), out age) || age < 0 || age > 100)
            {
                MessageBox.Show("Age must be between 0 and 100.");
                return;
            }

            try
            {
                User owner = ownerComboBox.SelectedItem as User;
                Pet pet = new Pet();
                pet.Name = nameTextBox.Text.Trim();
                pet.PetType = petTypeTextBox.Text.Trim();
                pet.Breed = breedTextBox.Text.Trim();
                pet.Age = age;
                pet.Gender = genderComboBox.SelectedItem != null ? genderComboBox.SelectedItem.ToString() : "";
                pet.OwnerId = owner.UserId;
                petController.Add(pet);
                MessageBox.Show("Pet registered.");
                nameTextBox.Clear();
                petTypeTextBox.Clear();
                breedTextBox.Clear();
                ageTextBox.Clear();
                genderComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not register pet: " + ex.Message, "Error",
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