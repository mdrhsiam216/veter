using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class PetOwnerDashboard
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
            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.logoutButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.myProfileButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.vaccinationsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.prescriptionsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.medicalHistoryButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.requestAppointmentButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.myPetsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.welcomeLabel = new Label();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            this.mainPanel.Anchor = AnchorStyles.None;
            this.mainPanel.Controls.Add(this.logoutButton);
            this.mainPanel.Controls.Add(this.myProfileButton);
            this.mainPanel.Controls.Add(this.vaccinationsButton);
            this.mainPanel.Controls.Add(this.prescriptionsButton);
            this.mainPanel.Controls.Add(this.medicalHistoryButton);
            this.mainPanel.Controls.Add(this.requestAppointmentButton);
            this.mainPanel.Controls.Add(this.myPetsButton);
            this.mainPanel.Controls.Add(this.welcomeLabel);
            this.mainPanel.Location = new Point(194, 20);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new Size(512, 560);
            this.mainPanel.TabIndex = 0;
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.welcomeLabel.ForeColor = Color.White;
            this.welcomeLabel.Location = new Point(50, 25);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Text = "Welcome, Pet Owner";
            // 
            StylePrimary(this.myPetsButton);
            this.myPetsButton.Location = new Point(132, 80);
            this.myPetsButton.Size = new Size(248, 50);
            this.myPetsButton.Text = "My Pets";
            this.myPetsButton.Click += new EventHandler(this.myPetsButton_Click);
            // 
            StylePrimary(this.requestAppointmentButton);
            this.requestAppointmentButton.Location = new Point(132, 140);
            this.requestAppointmentButton.Size = new Size(248, 50);
            this.requestAppointmentButton.Text = "Request Appointment";
            this.requestAppointmentButton.Click += new EventHandler(this.requestAppointmentButton_Click);
            // 
            StylePrimary(this.medicalHistoryButton);
            this.medicalHistoryButton.Location = new Point(132, 200);
            this.medicalHistoryButton.Size = new Size(248, 50);
            this.medicalHistoryButton.Text = "Medical History";
            this.medicalHistoryButton.Click += new EventHandler(this.medicalHistoryButton_Click);
            // 
            StylePrimary(this.prescriptionsButton);
            this.prescriptionsButton.Location = new Point(132, 260);
            this.prescriptionsButton.Size = new Size(248, 50);
            this.prescriptionsButton.Text = "Prescriptions";
            this.prescriptionsButton.Click += new EventHandler(this.prescriptionsButton_Click);
            // 
            StylePrimary(this.vaccinationsButton);
            this.vaccinationsButton.Location = new Point(132, 320);
            this.vaccinationsButton.Size = new Size(248, 50);
            this.vaccinationsButton.Text = "Vaccinations";
            this.vaccinationsButton.Click += new EventHandler(this.vaccinationsButton_Click);
            // 
            StylePrimary(this.myProfileButton);
            this.myProfileButton.Location = new Point(132, 380);
            this.myProfileButton.Size = new Size(248, 50);
            this.myProfileButton.Text = "My Profile";
            this.myProfileButton.Click += new EventHandler(this.myProfileButton_Click);
            // 
            StylePrimary(this.logoutButton);
            this.logoutButton.Location = new Point(132, 480);
            this.logoutButton.Size = new Size(248, 50);
            this.logoutButton.Text = "Logout";
            this.logoutButton.Click += new EventHandler(this.logoutButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.mainPanel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PetOwnerDashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pet Owner Dashboard";
            this.Load += new EventHandler(this.PetOwnerDashboard_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        private void StylePrimary(Guna.UI2.WinForms.Guna2GradientButton btn)
        {
            FormUiHelper.StyleTealButton(btn);
        }

        private Guna.UI2.WinForms.Guna2Panel mainPanel;
        private Label welcomeLabel;
        private Guna.UI2.WinForms.Guna2GradientButton myPetsButton;
        private Guna.UI2.WinForms.Guna2GradientButton requestAppointmentButton;
        private Guna.UI2.WinForms.Guna2GradientButton medicalHistoryButton;
        private Guna.UI2.WinForms.Guna2GradientButton prescriptionsButton;
        private Guna.UI2.WinForms.Guna2GradientButton vaccinationsButton;
        private Guna.UI2.WinForms.Guna2GradientButton myProfileButton;
        private Guna.UI2.WinForms.Guna2GradientButton logoutButton;
    }
}