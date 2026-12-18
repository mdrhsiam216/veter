using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class AppointmentCreateForm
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
            this.petLabel = new Label();
            this.petComboBox = new ComboBox();
            this.doctorLabel = new Label();
            this.doctorComboBox = new ComboBox();
            this.dateLabel = new Label();
            this.datePicker = new DateTimePicker();
            this.timeLabel = new Label();
            this.timeTextBox = new TextBox();
            this.statusLabel = new Label();
            this.statusTextBox = new TextBox();
            this.saveButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(270, 50);
            this.titleLabel.Text = "Create / Assign Appointment";
            // 
            this.petLabel.AutoSize = true;
            this.petLabel.Location = new Point(250, 120);
            this.petLabel.Text = "Pet";
            this.petComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.petComboBox.Location = new Point(250, 138);
            this.petComboBox.Size = new Size(400, 23);
            // 
            this.doctorLabel.AutoSize = true;
            this.doctorLabel.Location = new Point(250, 175);
            this.doctorLabel.Text = "Doctor";
            this.doctorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.doctorComboBox.Location = new Point(250, 193);
            this.doctorComboBox.Size = new Size(400, 23);
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Location = new Point(250, 230);
            this.dateLabel.Text = "Date";
            this.datePicker.Location = new Point(250, 248);
            this.datePicker.Size = new Size(200, 23);
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new Point(470, 230);
            this.timeLabel.Text = "Time";
            this.timeTextBox.Location = new Point(470, 248);
            this.timeTextBox.Size = new Size(180, 23);
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new Point(250, 285);
            this.statusLabel.Text = "Status";
            this.statusTextBox.Location = new Point(250, 303);
            this.statusTextBox.Size = new Size(200, 23);
            // 
            StylePrimary(this.saveButton);
            this.saveButton.Location = new Point(250, 360);
            this.saveButton.Size = new Size(190, 45);
            this.saveButton.Text = "Save Appointment";
            this.saveButton.Click += new EventHandler(this.saveButton_Click);
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(460, 360);
            this.backButton.Size = new Size(190, 45);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.statusTextBox);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.timeTextBox);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.datePicker);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.doctorComboBox);
            this.Controls.Add(this.doctorLabel);
            this.Controls.Add(this.petComboBox);
            this.Controls.Add(this.petLabel);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AppointmentCreateForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Create Appointment";
            this.Load += new EventHandler(this.AppointmentCreateForm_Load);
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
        private Label petLabel;
        private ComboBox petComboBox;
        private Label doctorLabel;
        private ComboBox doctorComboBox;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Label timeLabel;
        private TextBox timeTextBox;
        private Label statusLabel;
        private TextBox statusTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton saveButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}