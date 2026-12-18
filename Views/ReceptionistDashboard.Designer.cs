using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class ReceptionistDashboard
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
            this.paymentsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.followUpButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.appointmentButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.registerPetButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.registerOwnerButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.welcomeLabel = new Label();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            this.mainPanel.Anchor = AnchorStyles.None;
            this.mainPanel.Controls.Add(this.logoutButton);
            this.mainPanel.Controls.Add(this.paymentsButton);
            this.mainPanel.Controls.Add(this.followUpButton);
            this.mainPanel.Controls.Add(this.appointmentButton);
            this.mainPanel.Controls.Add(this.registerPetButton);
            this.mainPanel.Controls.Add(this.registerOwnerButton);
            this.mainPanel.Controls.Add(this.welcomeLabel);
            this.mainPanel.Location = new Point(194, 35);
            this.mainPanel.Size = new Size(512, 520);
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.welcomeLabel.ForeColor = Color.White;
            this.welcomeLabel.Location = new Point(50, 25);
            this.welcomeLabel.Text = "Welcome, Receptionist";
            // 
            StylePrimary(this.registerOwnerButton);
            this.registerOwnerButton.Location = new Point(132, 80);
            this.registerOwnerButton.Size = new Size(248, 50);
            this.registerOwnerButton.Text = "Register Pet Owner";
            this.registerOwnerButton.Click += new EventHandler(this.registerOwnerButton_Click);
            // 
            StylePrimary(this.registerPetButton);
            this.registerPetButton.Location = new Point(132, 140);
            this.registerPetButton.Size = new Size(248, 50);
            this.registerPetButton.Text = "Register Pet";
            this.registerPetButton.Click += new EventHandler(this.registerPetButton_Click);
            // 
            StylePrimary(this.appointmentButton);
            this.appointmentButton.Location = new Point(132, 200);
            this.appointmentButton.Size = new Size(248, 50);
            this.appointmentButton.Text = "Create / Assign Appointment";
            this.appointmentButton.Click += new EventHandler(this.appointmentButton_Click);
            // 
            StylePrimary(this.followUpButton);
            this.followUpButton.Location = new Point(132, 260);
            this.followUpButton.Size = new Size(248, 50);
            this.followUpButton.Text = "Follow-up Schedule";
            this.followUpButton.Click += new EventHandler(this.followUpButton_Click);
            // 
            StylePrimary(this.paymentsButton);
            this.paymentsButton.Location = new Point(132, 320);
            this.paymentsButton.Size = new Size(248, 50);
            this.paymentsButton.Text = "Payments";
            this.paymentsButton.Click += new EventHandler(this.paymentsButton_Click);
            // 
            StylePrimary(this.logoutButton);
            this.logoutButton.Location = new Point(132, 430);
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
            this.Name = "ReceptionistDashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Receptionist Dashboard";
            this.Load += new EventHandler(this.ReceptionistDashboard_Load);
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
        private Guna.UI2.WinForms.Guna2GradientButton registerOwnerButton;
        private Guna.UI2.WinForms.Guna2GradientButton registerPetButton;
        private Guna.UI2.WinForms.Guna2GradientButton appointmentButton;
        private Guna.UI2.WinForms.Guna2GradientButton followUpButton;
        private Guna.UI2.WinForms.Guna2GradientButton paymentsButton;
        private Guna.UI2.WinForms.Guna2GradientButton logoutButton;
    }
}