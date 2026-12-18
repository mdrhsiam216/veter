using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class AdminDashboard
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
            this.reportsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.manageVetsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.manageUsersButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.welcomeLabel = new Label();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            this.mainPanel.Anchor = AnchorStyles.None;
            this.mainPanel.Controls.Add(this.logoutButton);
            this.mainPanel.Controls.Add(this.reportsButton);
            this.mainPanel.Controls.Add(this.manageVetsButton);
            this.mainPanel.Controls.Add(this.manageUsersButton);
            this.mainPanel.Controls.Add(this.welcomeLabel);
            this.mainPanel.Location = new Point(194, 50);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new Size(512, 500);
            this.mainPanel.TabIndex = 0;
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.welcomeLabel.ForeColor = Color.White;
            this.welcomeLabel.Location = new Point(80, 30);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Text = "Welcome, Admin";
            // 
            FormUiHelper.StyleTealButton(this.manageUsersButton);
            this.manageUsersButton.Location = new Point(132, 100);
            this.manageUsersButton.Size = new Size(248, 55);
            this.manageUsersButton.Text = "Manage Users";
            this.manageUsersButton.Click += new EventHandler(this.manageUsersButton_Click);
            // 
            FormUiHelper.StyleTealButton(this.manageVetsButton);
            this.manageVetsButton.Location = new Point(132, 175);
            this.manageVetsButton.Size = new Size(248, 55);
            this.manageVetsButton.Text = "Manage Veterinarians";
            this.manageVetsButton.Click += new EventHandler(this.manageVetsButton_Click);
            // 
            FormUiHelper.StyleTealButton(this.reportsButton);
            this.reportsButton.Location = new Point(132, 250);
            this.reportsButton.Size = new Size(248, 55);
            this.reportsButton.Text = "Reports";
            this.reportsButton.Click += new EventHandler(this.reportsButton_Click);
            // 
            FormUiHelper.StyleTealButton(this.logoutButton);
            this.logoutButton.Location = new Point(132, 390);
            this.logoutButton.Size = new Size(248, 55);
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
            this.Name = "AdminDashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.Load += new EventHandler(this.AdminDashboard_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2Panel mainPanel;
        private Label welcomeLabel;
        private Guna.UI2.WinForms.Guna2GradientButton manageUsersButton;
        private Guna.UI2.WinForms.Guna2GradientButton manageVetsButton;
        private Guna.UI2.WinForms.Guna2GradientButton reportsButton;
        private Guna.UI2.WinForms.Guna2GradientButton logoutButton;
    }
}