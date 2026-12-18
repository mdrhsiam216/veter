using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class ReceptionistFollowUpForm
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
            this.followUpGrid = new DataGridView();
            this.petIdLabel = new Label();
            this.petIdLabelValue = new Label();
            this.doctorIdLabel = new Label();
            this.doctorIdLabelValue = new Label();
            this.appointmentDateLabel = new Label();
            this.appointmentDatePicker = new DateTimePicker();
            this.timeLabel = new Label();
            this.timeTextBox = new TextBox();
            this.statusLabel = new Label();
            this.statusTextBox = new TextBox();
            this.createAppointmentButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.followUpGrid)).BeginInit();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Follow-up Schedule";
            // 
            this.followUpGrid.AllowUserToAddRows = false;
            this.followUpGrid.AllowUserToDeleteRows = false;
            this.followUpGrid.BackgroundColor = Color.White;
            this.followUpGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.followUpGrid.Location = new Point(20, 50);
            this.followUpGrid.MultiSelect = false;
            this.followUpGrid.ReadOnly = true;
            this.followUpGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.followUpGrid.Size = new Size(860, 280);
            this.followUpGrid.SelectionChanged += new EventHandler(this.followUpGrid_SelectionChanged);
            // 
            this.petIdLabel.AutoSize = true;
            this.petIdLabel.Location = new Point(20, 350);
            this.petIdLabel.Text = "Pet Id:";
            this.petIdLabelValue.AutoSize = true;
            this.petIdLabelValue.Location = new Point(70, 350);
            this.petIdLabelValue.Text = "-";
            // 
            this.doctorIdLabel.AutoSize = true;
            this.doctorIdLabel.Location = new Point(150, 350);
            this.doctorIdLabel.Text = "Doctor Id:";
            this.doctorIdLabelValue.AutoSize = true;
            this.doctorIdLabelValue.Location = new Point(220, 350);
            this.doctorIdLabelValue.Text = "-";
            // 
            this.appointmentDateLabel.AutoSize = true;
            this.appointmentDateLabel.Location = new Point(20, 385);
            this.appointmentDateLabel.Text = "Appointment Date";
            this.appointmentDatePicker.Location = new Point(20, 403);
            this.appointmentDatePicker.Size = new Size(200, 23);
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new Point(240, 385);
            this.timeLabel.Text = "Time";
            this.timeTextBox.Location = new Point(240, 403);
            this.timeTextBox.Size = new Size(150, 23);
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new Point(410, 385);
            this.statusLabel.Text = "Status";
            this.statusTextBox.Location = new Point(410, 403);
            this.statusTextBox.Size = new Size(120, 23);
            // 
            StylePrimary(this.createAppointmentButton);
            this.createAppointmentButton.Location = new Point(20, 450);
            this.createAppointmentButton.Size = new Size(220, 45);
            this.createAppointmentButton.Text = "Create Next Appointment";
            this.createAppointmentButton.Click += new EventHandler(this.createAppointmentButton_Click);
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
            this.Controls.Add(this.createAppointmentButton);
            this.Controls.Add(this.statusTextBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.timeTextBox);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.appointmentDatePicker);
            this.Controls.Add(this.appointmentDateLabel);
            this.Controls.Add(this.doctorIdLabelValue);
            this.Controls.Add(this.doctorIdLabel);
            this.Controls.Add(this.petIdLabelValue);
            this.Controls.Add(this.petIdLabel);
            this.Controls.Add(this.followUpGrid);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReceptionistFollowUpForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Follow-up Schedule";
            this.Load += new EventHandler(this.ReceptionistFollowUpForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.followUpGrid)).EndInit();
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
        private DataGridView followUpGrid;
        private Label petIdLabel;
        private Label petIdLabelValue;
        private Label doctorIdLabel;
        private Label doctorIdLabelValue;
        private Label appointmentDateLabel;
        private DateTimePicker appointmentDatePicker;
        private Label timeLabel;
        private TextBox timeTextBox;
        private Label statusLabel;
        private TextBox statusTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton createAppointmentButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}