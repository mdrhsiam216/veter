using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class ManageUsersForm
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
            this.usersGrid = new DataGridView();
            this.nameLabel = new Label();
            this.nameTextBox = new TextBox();
            this.passwordLabel = new Label();
            this.passwordTextBox = new TextBox();
            this.emailLabel = new Label();
            this.emailTextBox = new TextBox();
            this.phoneLabel = new Label();
            this.phoneTextBox = new TextBox();
            this.securityAnswerLabel = new Label();
            this.securityAnswerTextBox = new TextBox();
            this.roleLabel = new Label();
            this.roleComboBox = new ComboBox();
            this.specializationLabel = new Label();
            this.specializationTextBox = new TextBox();
            this.licenseLabel = new Label();
            this.licenseTextBox = new TextBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.deleteButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.titleLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // usersGrid
            // 
            this.usersGrid.AllowUserToAddRows = false;
            this.usersGrid.AllowUserToDeleteRows = false;
            this.usersGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.usersGrid.BackgroundColor = Color.White;
            this.usersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.usersGrid.Location = new Point(20, 50);
            this.usersGrid.MultiSelect = false;
            this.usersGrid.Name = "usersGrid";
            this.usersGrid.ReadOnly = true;
            this.usersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.usersGrid.Size = new Size(860, 220);
            this.usersGrid.TabIndex = 0;
            this.usersGrid.SelectionChanged += new EventHandler(this.usersGrid_SelectionChanged);
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "Manage Users";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new Point(20, 290);
            this.nameLabel.Text = "Name";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new Point(20, 308);
            this.nameTextBox.Size = new Size(150, 23);
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new Point(190, 290);
            this.passwordLabel.Text = "Password";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Location = new Point(190, 308);
            this.passwordTextBox.Size = new Size(120, 23);
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new Point(330, 290);
            this.emailLabel.Text = "Email";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Location = new Point(330, 308);
            this.emailTextBox.Size = new Size(160, 23);
            // 
            // phoneLabel
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Location = new Point(510, 290);
            this.phoneLabel.Text = "Phone";
            // 
            // phoneTextBox
            // 
            this.phoneTextBox.Location = new Point(510, 308);
            this.phoneTextBox.Size = new Size(120, 23);
            // 
            // securityAnswerLabel
            // 
            this.securityAnswerLabel.AutoSize = true;
            this.securityAnswerLabel.Location = new Point(650, 290);
            this.securityAnswerLabel.Text = "Security Answer";
            // 
            // securityAnswerTextBox
            // 
            this.securityAnswerTextBox.Location = new Point(650, 308);
            this.securityAnswerTextBox.Size = new Size(130, 23);
            // 
            // roleLabel
            // 
            this.roleLabel.AutoSize = true;
            this.roleLabel.Location = new Point(20, 345);
            this.roleLabel.Text = "Role";
            // 
            // roleComboBox
            // 
            this.roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.roleComboBox.Location = new Point(20, 363);
            this.roleComboBox.Size = new Size(150, 23);
            this.roleComboBox.SelectedIndexChanged += new EventHandler(this.roleComboBox_SelectedIndexChanged);
            // 
            // specializationLabel
            // 
            this.specializationLabel.AutoSize = true;
            this.specializationLabel.Location = new Point(190, 345);
            this.specializationLabel.Text = "Specialization";
            // 
            // specializationTextBox
            // 
            this.specializationTextBox.Location = new Point(190, 363);
            this.specializationTextBox.Size = new Size(180, 23);
            this.specializationTextBox.Text = "General";
            // 
            // licenseLabel
            // 
            this.licenseLabel.AutoSize = true;
            this.licenseLabel.Location = new Point(390, 345);
            this.licenseLabel.Text = "License Number";
            // 
            // licenseTextBox
            // 
            this.licenseTextBox.Location = new Point(390, 363);
            this.licenseTextBox.Size = new Size(150, 23);
            this.licenseTextBox.Text = "N/A";
            // 
            // addButton
            // 
            StylePrimary(this.addButton);
            this.addButton.Location = new Point(20, 420);
            this.addButton.Size = new Size(120, 40);
            this.addButton.Text = "Add";
            this.addButton.Click += new EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            StylePrimary(this.updateButton);
            this.updateButton.Location = new Point(150, 420);
            this.updateButton.Size = new Size(120, 40);
            this.updateButton.Text = "Update";
            this.updateButton.Click += new EventHandler(this.updateButton_Click);
            // 
            // deleteButton
            // 
            StylePrimary(this.deleteButton);
            this.deleteButton.Location = new Point(280, 420);
            this.deleteButton.Size = new Size(120, 40);
            this.deleteButton.Text = "Delete";
            this.deleteButton.Click += new EventHandler(this.deleteButton_Click);
            // 
            // backButton
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(750, 540);
            this.backButton.Size = new Size(130, 40);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            // ManageUsersForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.licenseTextBox);
            this.Controls.Add(this.licenseLabel);
            this.Controls.Add(this.specializationTextBox);
            this.Controls.Add(this.specializationLabel);
            this.Controls.Add(this.roleComboBox);
            this.Controls.Add(this.roleLabel);
            this.Controls.Add(this.securityAnswerTextBox);
            this.Controls.Add(this.securityAnswerLabel);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.usersGrid);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManageUsersForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Manage Users";
            this.Load += new EventHandler(this.ManageUsersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).EndInit();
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

        private DataGridView usersGrid;
        private Label titleLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label securityAnswerLabel;
        private TextBox securityAnswerTextBox;
        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label specializationLabel;
        private TextBox specializationTextBox;
        private Label licenseLabel;
        private TextBox licenseTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton deleteButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}