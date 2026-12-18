namespace VeterinarianManagement.Views
{
    partial class HealthCheckupForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.appointmentIdLabel = new System.Windows.Forms.Label();
            this.appointmentIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.petIdLabel = new System.Windows.Forms.Label();
            this.petIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.doctorIdLabel = new System.Windows.Forms.Label();
            this.doctorIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.diagnosisLabel = new System.Windows.Forms.Label();
            this.diagnosisField = new Guna.UI2.WinForms.Guna2TextBox();
            this.treatmentLabel = new System.Windows.Forms.Label();
            this.treatmentField = new Guna.UI2.WinForms.Guna2TextBox();
            this.visitDateLabel = new System.Windows.Forms.Label();
            this.visitDatePicker = new System.Windows.Forms.DateTimePicker();
            this.followUpDateLabel = new System.Windows.Forms.Label();
            this.followUpDatePicker = new System.Windows.Forms.DateTimePicker();
            this.saveButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.completeAppointmentButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(250, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Health Checkup";
            // 
            // appointmentIdLabel
            // 
            this.appointmentIdLabel.AutoSize = true;
            this.appointmentIdLabel.Location = new System.Drawing.Point(200, 60);
            this.appointmentIdLabel.Name = "appointmentIdLabel";
            this.appointmentIdLabel.Size = new System.Drawing.Size(99, 16);
            this.appointmentIdLabel.TabIndex = 1;
            this.appointmentIdLabel.Text = "Appointment Id";
            // 
            // appointmentIdField
            // 
            this.appointmentIdField.BorderRadius = 6;
            this.appointmentIdField.Location = new System.Drawing.Point(350, 53);
            this.appointmentIdField.Name = "appointmentIdField";
            this.appointmentIdField.Size = new System.Drawing.Size(300, 36);
            this.appointmentIdField.TabIndex = 2;
            // 
            // petIdLabel
            // 
            this.petIdLabel.AutoSize = true;
            this.petIdLabel.Location = new System.Drawing.Point(200, 110);
            this.petIdLabel.Name = "petIdLabel";
            this.petIdLabel.Size = new System.Drawing.Size(44, 16);
            this.petIdLabel.TabIndex = 3;
            this.petIdLabel.Text = "Pet Id";
            // 
            // petIdField
            // 
            this.petIdField.BorderRadius = 6;
            this.petIdField.Location = new System.Drawing.Point(350, 103);
            this.petIdField.Name = "petIdField";
            this.petIdField.Size = new System.Drawing.Size(300, 36);
            this.petIdField.TabIndex = 4;
            // 
            // doctorIdLabel
            // 
            this.doctorIdLabel.AutoSize = true;
            this.doctorIdLabel.Location = new System.Drawing.Point(200, 160);
            this.doctorIdLabel.Name = "doctorIdLabel";
            this.doctorIdLabel.Size = new System.Drawing.Size(61, 16);
            this.doctorIdLabel.TabIndex = 5;
            this.doctorIdLabel.Text = "Doctor Id";
            // 
            // doctorIdField
            // 
            this.doctorIdField.BorderRadius = 6;
            this.doctorIdField.Location = new System.Drawing.Point(350, 153);
            this.doctorIdField.Name = "doctorIdField";
            this.doctorIdField.Size = new System.Drawing.Size(300, 36);
            this.doctorIdField.TabIndex = 6;
            // 
            // diagnosisLabel
            // 
            this.diagnosisLabel.AutoSize = true;
            this.diagnosisLabel.Location = new System.Drawing.Point(200, 210);
            this.diagnosisLabel.Name = "diagnosisLabel";
            this.diagnosisLabel.Size = new System.Drawing.Size(67, 16);
            this.diagnosisLabel.TabIndex = 7;
            this.diagnosisLabel.Text = "Diagnosis";
            // 
            // diagnosisField
            // 
            this.diagnosisField.BorderRadius = 6;
            this.diagnosisField.Location = new System.Drawing.Point(350, 203);
            this.diagnosisField.Multiline = true;
            this.diagnosisField.Name = "diagnosisField";
            this.diagnosisField.Size = new System.Drawing.Size(300, 70);
            this.diagnosisField.TabIndex = 8;
            // 
            // treatmentLabel
            // 
            this.treatmentLabel.AutoSize = true;
            this.treatmentLabel.Location = new System.Drawing.Point(200, 290);
            this.treatmentLabel.Name = "treatmentLabel";
            this.treatmentLabel.Size = new System.Drawing.Size(69, 16);
            this.treatmentLabel.TabIndex = 9;
            this.treatmentLabel.Text = "Treatment";
            // 
            // treatmentField
            // 
            this.treatmentField.BorderRadius = 6;
            this.treatmentField.Location = new System.Drawing.Point(350, 283);
            this.treatmentField.Multiline = true;
            this.treatmentField.Name = "treatmentField";
            this.treatmentField.Size = new System.Drawing.Size(300, 70);
            this.treatmentField.TabIndex = 10;
            // 
            // visitDateLabel
            // 
            this.visitDateLabel.AutoSize = true;
            this.visitDateLabel.Location = new System.Drawing.Point(200, 370);
            this.visitDateLabel.Name = "visitDateLabel";
            this.visitDateLabel.Size = new System.Drawing.Size(64, 16);
            this.visitDateLabel.TabIndex = 11;
            this.visitDateLabel.Text = "Visit Date";
            // 
            // visitDatePicker
            // 
            this.visitDatePicker.Location = new System.Drawing.Point(350, 365);
            this.visitDatePicker.Name = "visitDatePicker";
            this.visitDatePicker.Size = new System.Drawing.Size(300, 22);
            this.visitDatePicker.TabIndex = 12;
            // 
            // followUpDateLabel
            // 
            this.followUpDateLabel.AutoSize = true;
            this.followUpDateLabel.Location = new System.Drawing.Point(200, 410);
            this.followUpDateLabel.Name = "followUpDateLabel";
            this.followUpDateLabel.Size = new System.Drawing.Size(95, 16);
            this.followUpDateLabel.TabIndex = 13;
            this.followUpDateLabel.Text = "Follow-up Date";
            // 
            // followUpDatePicker
            // 
            this.followUpDatePicker.Location = new System.Drawing.Point(350, 405);
            this.followUpDatePicker.Name = "followUpDatePicker";
            this.followUpDatePicker.Size = new System.Drawing.Size(300, 22);
            this.followUpDatePicker.TabIndex = 14;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(350, 450);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(140, 40);
            this.saveButton.TabIndex = 15;
            this.saveButton.Text = "Save Record";
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // completeAppointmentButton
            // 
            this.completeAppointmentButton.Location = new System.Drawing.Point(510, 450);
            this.completeAppointmentButton.Name = "completeAppointmentButton";
            this.completeAppointmentButton.Size = new System.Drawing.Size(200, 40);
            this.completeAppointmentButton.TabIndex = 16;
            this.completeAppointmentButton.Text = "Complete Appointment";
            this.completeAppointmentButton.Click += new System.EventHandler(this.completeAppointmentButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 17;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // HealthCheckupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.completeAppointmentButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.followUpDatePicker);
            this.Controls.Add(this.followUpDateLabel);
            this.Controls.Add(this.visitDatePicker);
            this.Controls.Add(this.visitDateLabel);
            this.Controls.Add(this.treatmentField);
            this.Controls.Add(this.treatmentLabel);
            this.Controls.Add(this.diagnosisField);
            this.Controls.Add(this.diagnosisLabel);
            this.Controls.Add(this.doctorIdField);
            this.Controls.Add(this.doctorIdLabel);
            this.Controls.Add(this.petIdField);
            this.Controls.Add(this.petIdLabel);
            this.Controls.Add(this.appointmentIdField);
            this.Controls.Add(this.appointmentIdLabel);
            this.Controls.Add(this.titleLabel);
            this.Name = "HealthCheckupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Health Checkup";
            this.Load += new System.EventHandler(this.HealthCheckupForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label appointmentIdLabel;
        private Guna.UI2.WinForms.Guna2TextBox appointmentIdField;
        private System.Windows.Forms.Label petIdLabel;
        private Guna.UI2.WinForms.Guna2TextBox petIdField;
        private System.Windows.Forms.Label doctorIdLabel;
        private Guna.UI2.WinForms.Guna2TextBox doctorIdField;
        private System.Windows.Forms.Label diagnosisLabel;
        private Guna.UI2.WinForms.Guna2TextBox diagnosisField;
        private System.Windows.Forms.Label treatmentLabel;
        private Guna.UI2.WinForms.Guna2TextBox treatmentField;
        private System.Windows.Forms.Label visitDateLabel;
        private System.Windows.Forms.DateTimePicker visitDatePicker;
        private System.Windows.Forms.Label followUpDateLabel;
        private System.Windows.Forms.DateTimePicker followUpDatePicker;
        private Guna.UI2.WinForms.Guna2GradientButton saveButton;
        private Guna.UI2.WinForms.Guna2GradientButton completeAppointmentButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}