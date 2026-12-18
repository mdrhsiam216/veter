using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VeterinarianManagement.Controller;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class PaymentsForm : Form
    {
        private readonly PaymentController paymentController = new PaymentController();
        private readonly UserController userController = new UserController();
        private readonly PetController petController = new PetController();
        private int selectedPaymentId;

        private class IdDisplayItem
        {
            public int Id { get; set; }
            public string Display { get; set; }
            public override string ToString()
            {
                return Display;
            }
        }

        public PaymentsForm()
        {
            InitializeComponent();
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            FormUiHelper.ConfigureGrid(paymentsGrid);
            paymentDatePicker.Value = DateTime.Today;
            ownerComboBox.SelectedIndexChanged += ownerComboBox_SelectedIndexChanged;
            LoadOwnerCombo();
            RefreshPetComboForOwner();
            LoadPayments();
        }

        private void LoadOwnerCombo()
        {
            List<IdDisplayItem> owners = new List<IdDisplayItem>();
            foreach (User u in userController.GetUsersByRole("PetOwner"))
            {
                owners.Add(new IdDisplayItem { Id = u.UserId, Display = u.UserId + " - " + u.Name });
            }
            ownerComboBox.DataSource = owners;
        }

        private void ownerComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshPetComboForOwner();
        }

        private void RefreshPetComboForOwner()
        {
            List<IdDisplayItem> pets = new List<IdDisplayItem>();
            pets.Add(new IdDisplayItem { Id = 0, Display = "(none)" });
            IdDisplayItem ownerItem = ownerComboBox.SelectedItem as IdDisplayItem;
            if (ownerItem != null && ownerItem.Id > 0)
            {
                foreach (Pet p in petController.GetByOwnerId(ownerItem.Id))
                {
                    pets.Add(new IdDisplayItem { Id = p.Id, Display = p.Id + " - " + p.Name });
                }
            }
            petComboBox.DataSource = pets;
        }

        private void LoadPayments()
        {
            paymentsGrid.DataSource = null;
            paymentsGrid.AutoGenerateColumns = true;
            paymentsGrid.DataSource = paymentController.GetAll();
        }

        private void paymentsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (paymentsGrid.SelectedRows.Count == 0)
                return;
            Payment p = paymentsGrid.SelectedRows[0].DataBoundItem as Payment;
            if (p == null)
                return;
            selectedPaymentId = p.Id;
            SelectComboById(ownerComboBox, p.OwnerId);
            SelectComboById(petComboBox, p.PetId);
            amountTextBox.Text = p.Amount.ToString();
            if (p.PaymentDate == DateTime.MinValue) paymentDatePicker.Value = DateTime.Today; else paymentDatePicker.Value = p.PaymentDate;
            noteTextBox.Text = p.Note;
        }

        private void SelectComboById(ComboBox combo, int id)
        {
            foreach (object item in combo.Items)
            {
                IdDisplayItem di = item as IdDisplayItem;
                if (di != null && di.Id == id)
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }

        private bool ValidatePaymentFields(bool requireId)
        {
            if (requireId && selectedPaymentId <= 0)
            {
                MessageBox.Show("Select a payment from the grid.");
                return false;
            }
            decimal amount;
            if (!decimal.TryParse(amountTextBox.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid amount.");
                return false;
            }
            if (ownerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select an owner.");
                return false;
            }
            if (petComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select a pet or (none).");
                return false;
            }

            IdDisplayItem ownerItem = ownerComboBox.SelectedItem as IdDisplayItem;
            IdDisplayItem petItem = petComboBox.SelectedItem as IdDisplayItem;
            if (petItem != null && petItem.Id > 0)
            {
                Pet pet = petController.GetById(petItem.Id);
                if (pet == null || pet.OwnerId != ownerItem.Id)
                {
                    MessageBox.Show("Selected pet does not belong to the selected owner.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        private Payment BuildPaymentFromFields()
        {
            IdDisplayItem ownerItem = ownerComboBox.SelectedItem as IdDisplayItem;
            IdDisplayItem petItem = petComboBox.SelectedItem as IdDisplayItem;
            Payment p = new Payment();
            p.OwnerId = ownerItem.Id;
            p.PetId = petItem != null ? petItem.Id : 0;
            p.Amount = decimal.Parse(amountTextBox.Text);
            p.PaymentDate = paymentDatePicker.Value.Date;
            p.Note = noteTextBox.Text.Trim();
            return p;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidatePaymentFields(false))
                return;
            try
            {
                paymentController.Add(BuildPaymentFromFields());
                MessageBox.Show("Payment added.");
                ClearFields();
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (!ValidatePaymentFields(true))
                return;
            try
            {
                Payment p = BuildPaymentFromFields();
                p.Id = selectedPaymentId;
                paymentController.Update(p);
                MessageBox.Show("Payment updated.");
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedPaymentId <= 0)
            {
                MessageBox.Show("Select a payment to delete.");
                return;
            }
            if (MessageBox.Show("Delete this payment?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                paymentController.Delete(selectedPaymentId);
                MessageBox.Show("Payment deleted.");
                ClearFields();
                LoadPayments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedPaymentId = 0;
            amountTextBox.Clear();
            noteTextBox.Clear();
            paymentDatePicker.Value = DateTime.Today;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new ReceptionistDashboard().Show();
            DestroyHandle();
        }
    }
}