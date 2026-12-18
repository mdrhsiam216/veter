using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class PetRegisterForm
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
            this.nameLabel = new Label();
            this.nameTextBox = new TextBox();
            this.petTypeLabel = new Label();
            this.petTypeTextBox = new TextBox();
            this.breedLabel = new Label();
            this.breedTextBox = new TextBox();
            this.ageLabel = new Label();
            this.ageTextBox = new TextBox();
            this.genderLabel = new Label();
            this.genderComboBox = new ComboBox();
            this.ownerLabel = new Label();
            this.ownerComboBox = new ComboBox();
            this.saveButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(320, 40);
            this.titleLabel.Text = "Register Pet";
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new Point(280, 100);
            this.nameLabel.Text = "Name";
            this.nameTextBox.Location = new Point(280, 118);
            this.nameTextBox.Size = new Size(340, 23);
            // 
            this.petTypeLabel.AutoSize = true;
            this.petTypeLabel.Location = new Point(280, 155);
            this.petTypeLabel.Text = "Pet Type";
            this.petTypeTextBox.Location = new Point(280, 173);
            this.petTypeTextBox.Size = new Size(340, 23);
            // 
            this.breedLabel.AutoSize = true;
            this.breedLabel.Location = new Point(280, 210);
            this.breedLabel.Text = "Breed";
            this.breedTextBox.Location = new Point(280, 228);
            this.breedTextBox.Size = new Size(340, 23);
            // 
            this.ageLabel.AutoSize = true;
            this.ageLabel.Location = new Point(280, 265);
            this.ageLabel.Text = "Age";
            this.ageTextBox.Location = new Point(280, 283);
            this.ageTextBox.Size = new Size(100, 23);
            // 
            this.genderLabel.AutoSize = true;
            this.genderLabel.Location = new Point(400, 265);
            this.genderLabel.Text = "Gender";
            this.genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.genderComboBox.Location = new Point(400, 283);
            this.genderComboBox.Size = new Size(220, 23);
            // 
            this.ownerLabel.AutoSize = true;
            this.ownerLabel.Location = new Point(280, 320);
            this.ownerLabel.Text = "Owner";
            this.ownerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ownerComboBox.Location = new Point(280, 338);
            this.ownerComboBox.Size = new Size(340, 23);
            // 
            StylePrimary(this.saveButton);
            this.saveButton.Location = new Point(280, 390);
            this.saveButton.Size = new Size(160, 45);
            this.saveButton.Text = "Save";
            this.saveButton.Click += new EventHandler(this.saveButton_Click);
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(460, 390);
            this.backButton.Size = new Size(160, 45);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.ownerComboBox);
            this.Controls.Add(this.ownerLabel);
            this.Controls.Add(this.genderComboBox);
            this.Controls.Add(this.genderLabel);
            this.Controls.Add(this.ageTextBox);
            this.Controls.Add(this.ageLabel);
            this.Controls.Add(this.breedTextBox);
            this.Controls.Add(this.breedLabel);
            this.Controls.Add(this.petTypeTextBox);
            this.Controls.Add(this.petTypeLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PetRegisterForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Register Pet";
            this.Load += new EventHandler(this.PetRegisterForm_Load);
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
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label petTypeLabel;
        private TextBox petTypeTextBox;
        private Label breedLabel;
        private TextBox breedTextBox;
        private Label ageLabel;
        private TextBox ageTextBox;
        private Label genderLabel;
        private ComboBox genderComboBox;
        private Label ownerLabel;
        private ComboBox ownerComboBox;
        private Guna.UI2.WinForms.Guna2GradientButton saveButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}