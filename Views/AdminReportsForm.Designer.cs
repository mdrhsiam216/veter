using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class AdminReportsForm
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
            this.totalUsersLabel = new Label();
            this.totalPetsLabel = new Label();
            this.totalAppointmentsLabel = new Label();
            this.totalRecordsLabel = new Label();
            this.totalPaymentsLabel = new Label();
            this.usersGrid = new DataGridView();
            this.petsGrid = new DataGridView();
            this.appointmentsGrid = new DataGridView();
            this.usersListLabel = new Label();
            this.petsListLabel = new Label();
            this.appointmentsListLabel = new Label();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.petsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.appointmentsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Admin Reports";
            // 
            this.totalUsersLabel.AutoSize = true;
            this.totalUsersLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.totalUsersLabel.Location = new Point(20, 50);
            this.totalUsersLabel.Text = "Total Users: 0";
            this.totalPetsLabel.AutoSize = true;
            this.totalPetsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.totalPetsLabel.Location = new Point(180, 50);
            this.totalPetsLabel.Text = "Total Pets: 0";
            this.totalAppointmentsLabel.AutoSize = true;
            this.totalAppointmentsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.totalAppointmentsLabel.Location = new Point(330, 50);
            this.totalAppointmentsLabel.Text = "Total Appointments: 0";
            this.totalRecordsLabel.AutoSize = true;
            this.totalRecordsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.totalRecordsLabel.Location = new Point(530, 50);
            this.totalRecordsLabel.Text = "Total Medical Records: 0";
            this.totalPaymentsLabel.AutoSize = true;
            this.totalPaymentsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.totalPaymentsLabel.Location = new Point(20, 75);
            this.totalPaymentsLabel.Text = "Total Payments: 0";
            // 
            this.usersListLabel.AutoSize = true;
            this.usersListLabel.Location = new Point(20, 105);
            this.usersListLabel.Text = "Users";
            this.usersGrid.AllowUserToAddRows = false;
            this.usersGrid.AllowUserToDeleteRows = false;
            this.usersGrid.BackgroundColor = Color.White;
            this.usersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.usersGrid.Location = new Point(20, 123);
            this.usersGrid.ReadOnly = true;
            this.usersGrid.Size = new Size(270, 180);
            // 
            this.petsListLabel.AutoSize = true;
            this.petsListLabel.Location = new Point(310, 105);
            this.petsListLabel.Text = "Pets";
            this.petsGrid.AllowUserToAddRows = false;
            this.petsGrid.AllowUserToDeleteRows = false;
            this.petsGrid.BackgroundColor = Color.White;
            this.petsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.petsGrid.Location = new Point(310, 123);
            this.petsGrid.ReadOnly = true;
            this.petsGrid.Size = new Size(270, 180);
            // 
            this.appointmentsListLabel.AutoSize = true;
            this.appointmentsListLabel.Location = new Point(600, 105);
            this.appointmentsListLabel.Text = "Appointments";
            this.appointmentsGrid.AllowUserToAddRows = false;
            this.appointmentsGrid.AllowUserToDeleteRows = false;
            this.appointmentsGrid.BackgroundColor = Color.White;
            this.appointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.appointmentsGrid.Location = new Point(600, 123);
            this.appointmentsGrid.ReadOnly = true;
            this.appointmentsGrid.Size = new Size(280, 180);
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
            this.Controls.Add(this.appointmentsGrid);
            this.Controls.Add(this.appointmentsListLabel);
            this.Controls.Add(this.petsGrid);
            this.Controls.Add(this.petsListLabel);
            this.Controls.Add(this.usersGrid);
            this.Controls.Add(this.usersListLabel);
            this.Controls.Add(this.totalPaymentsLabel);
            this.Controls.Add(this.totalRecordsLabel);
            this.Controls.Add(this.totalAppointmentsLabel);
            this.Controls.Add(this.totalPetsLabel);
            this.Controls.Add(this.totalUsersLabel);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminReportsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Admin Reports";
            this.Load += new EventHandler(this.AdminReportsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.usersGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.petsGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.appointmentsGrid)).EndInit();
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
        private Label totalUsersLabel;
        private Label totalPetsLabel;
        private Label totalAppointmentsLabel;
        private Label totalRecordsLabel;
        private Label totalPaymentsLabel;
        private Label usersListLabel;
        private DataGridView usersGrid;
        private Label petsListLabel;
        private DataGridView petsGrid;
        private Label appointmentsListLabel;
        private DataGridView appointmentsGrid;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}