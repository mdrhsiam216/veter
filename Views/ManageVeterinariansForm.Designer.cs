using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class ManageVeterinariansForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.titleLabel = new Label();
            this.vetsGrid = new DataGridView();
            this.doctorIdLabel = new Label();
            this.doctorIdLabelValue = new Label();
            this.userIdLabel = new Label();
            this.userIdLabelValue = new Label();
            this.vetNameLabel = new Label();
            this.vetNameLabelValue = new Label();
            this.specializationLabel = new Label();
            this.specializationTextBox = new TextBox();
            this.licenseLabel = new Label();
            this.licenseTextBox = new TextBox();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.newVetUserLabel = new Label();
            this.newVetUserCombo = new ComboBox();
            this.createSpecializationLabel = new Label();
            this.createSpecializationTextBox = new TextBox();
            this.createLicenseLabel = new Label();
            this.createLicenseTextBox = new TextBox();
            this.createVetRecordButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.vetsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Manage Veterinarians";
            // 
            this.vetsGrid.AllowUserToAddRows = false;
            this.vetsGrid.AllowUserToDeleteRows = false;
            this.vetsGrid.BackgroundColor = Color.White;
            this.vetsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.vetsGrid.Location = new Point(20, 50);
            this.vetsGrid.MultiSelect = false;
            this.vetsGrid.Name = "vetsGrid";
            this.vetsGrid.ReadOnly = true;
            this.vetsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.vetsGrid.Size = new Size(860, 230);
            this.vetsGrid.SelectionChanged += new EventHandler(this.vetsGrid_SelectionChanged);
            // 
            this.doctorIdLabel.AutoSize = true;
            this.doctorIdLabel.Location = new Point(20, 295);
            this.doctorIdLabel.Text = "Doctor Id:";
            this.doctorIdLabelValue.AutoSize = true;
            this.doctorIdLabelValue.Location = new Point(90, 295);
            this.doctorIdLabelValue.Text = "-";
            // 
            this.userIdLabel.AutoSize = true;
            this.userIdLabel.Location = new Point(180, 295);
            this.userIdLabel.Text = "User Id:";
            this.userIdLabelValue.AutoSize = true;
            this.userIdLabelValue.Location = new Point(240, 295);
            this.userIdLabelValue.Text = "-";
            // 
            this.vetNameLabel.AutoSize = true;
            this.vetNameLabel.Location = new Point(330, 295);
            this.vetNameLabel.Text = "Name:";
            this.vetNameLabelValue.AutoSize = true;
            this.vetNameLabelValue.Location = new Point(385, 295);
            this.vetNameLabelValue.Text = "-";
            // 
            this.specializationLabel.AutoSize = true;
            this.specializationLabel.Location = new Point(20, 325);
            this.specializationLabel.Text = "Specialization (edit selected)";
            this.specializationTextBox.Location = new Point(20, 343);
            this.specializationTextBox.Size = new Size(250, 23);
            // 
            this.licenseLabel.AutoSize = true;
            this.licenseLabel.Location = new Point(290, 325);
            this.licenseLabel.Text = "License Number (edit selected)";
            this.licenseTextBox.Location = new Point(290, 343);
            this.licenseTextBox.Size = new Size(200, 23);
            // 
            StylePrimary(this.updateButton);
            this.updateButton.Location = new Point(520, 335);
            this.updateButton.Size = new Size(120, 40);
            this.updateButton.Text = "Update";
            this.updateButton.Click += new EventHandler(this.updateButton_Click);
            // 
            this.newVetUserLabel.AutoSize = true;
            this.newVetUserLabel.Location = new Point(20, 395);
            this.newVetUserLabel.Text = "Create record for vet user";
            this.newVetUserCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.newVetUserCombo.Location = new Point(20, 413);
            this.newVetUserCombo.Size = new Size(250, 23);
            // 
            this.createSpecializationLabel.AutoSize = true;
            this.createSpecializationLabel.Location = new Point(290, 395);
            this.createSpecializationLabel.Text = "New specialization";
            this.createSpecializationTextBox.Location = new Point(290, 413);
            this.createSpecializationTextBox.Size = new Size(180, 23);
            this.createSpecializationTextBox.Text = "General";
            // 
            this.createLicenseLabel.AutoSize = true;
            this.createLicenseLabel.Location = new Point(490, 395);
            this.createLicenseLabel.Text = "New license";
            this.createLicenseTextBox.Location = new Point(490, 413);
            this.createLicenseTextBox.Size = new Size(150, 23);
            this.createLicenseTextBox.Text = "N/A";
            // 
            StylePrimary(this.createVetRecordButton);
            this.createVetRecordButton.Location = new Point(660, 405);
            this.createVetRecordButton.Size = new Size(200, 40);
            this.createVetRecordButton.Text = "Create Vet Record";
            this.createVetRecordButton.Click += new EventHandler(this.createVetRecordButton_Click);
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(750, 540);
            this.backButton.Size = new Size(130, 40);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.createVetRecordButton);
            this.Controls.Add(this.createLicenseTextBox);
            this.Controls.Add(this.createLicenseLabel);
            this.Controls.Add(this.createSpecializationTextBox);
            this.Controls.Add(this.createSpecializationLabel);
            this.Controls.Add(this.newVetUserCombo);
            this.Controls.Add(this.newVetUserLabel);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.licenseTextBox);
            this.Controls.Add(this.licenseLabel);
            this.Controls.Add(this.specializationTextBox);
            this.Controls.Add(this.specializationLabel);
            this.Controls.Add(this.vetNameLabelValue);
            this.Controls.Add(this.vetNameLabel);
            this.Controls.Add(this.userIdLabelValue);
            this.Controls.Add(this.userIdLabel);
            this.Controls.Add(this.doctorIdLabelValue);
            this.Controls.Add(this.doctorIdLabel);
            this.Controls.Add(this.vetsGrid);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManageVeterinariansForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Manage Veterinarians";
            this.Load += new EventHandler(this.ManageVeterinariansForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vetsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void StylePrimary(Guna.UI2.WinForms.Guna2GradientButton btn)
        {
            btn.BorderRadius = 8;
            btn.FillColor = Color.DarkSeaGreen;
            btn.FillColor2 = Color.CadetBlue;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private Label titleLabel;
        private DataGridView vetsGrid;
        private Label doctorIdLabel;
        private Label doctorIdLabelValue;
        private Label userIdLabel;
        private Label userIdLabelValue;
        private Label vetNameLabel;
        private Label vetNameLabelValue;
        private Label specializationLabel;
        private TextBox specializationTextBox;
        private Label licenseLabel;
        private TextBox licenseTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Label newVetUserLabel;
        private ComboBox newVetUserCombo;
        private Label createSpecializationLabel;
        private TextBox createSpecializationTextBox;
        private Label createLicenseLabel;
        private TextBox createLicenseTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton createVetRecordButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}
