namespace VeterinarianManagement.Views
{
    partial class RequestAppointmentForm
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
            this.petLabel = new System.Windows.Forms.Label();
            this.petCombo = new System.Windows.Forms.ComboBox();
            this.doctorLabel = new System.Windows.Forms.Label();
            this.doctorCombo = new System.Windows.Forms.ComboBox();
            this.dateLabel = new System.Windows.Forms.Label();
            this.appointmentDatePicker = new System.Windows.Forms.DateTimePicker();
            this.timeLabel = new System.Windows.Forms.Label();
            this.timeField = new Guna.UI2.WinForms.Guna2TextBox();
            this.submitButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(400, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Request Appointment";
            // 
            // petLabel
            // 
            this.petLabel.AutoSize = true;
            this.petLabel.Location = new System.Drawing.Point(250, 120);
            this.petLabel.Name = "petLabel";
            this.petLabel.Size = new System.Drawing.Size(27, 16);
            this.petLabel.TabIndex = 1;
            this.petLabel.Text = "Pet";
            // 
            // petCombo
            // 
            this.petCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.petCombo.FormattingEnabled = true;
            this.petCombo.Location = new System.Drawing.Point(380, 117);
            this.petCombo.Name = "petCombo";
            this.petCombo.Size = new System.Drawing.Size(280, 24);
            this.petCombo.TabIndex = 2;
            // 
            // doctorLabel
            // 
            this.doctorLabel.AutoSize = true;
            this.doctorLabel.Location = new System.Drawing.Point(250, 170);
            this.doctorLabel.Name = "doctorLabel";
            this.doctorLabel.Size = new System.Drawing.Size(47, 16);
            this.doctorLabel.TabIndex = 3;
            this.doctorLabel.Text = "Doctor";
            // 
            // doctorCombo
            // 
            this.doctorCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.doctorCombo.FormattingEnabled = true;
            this.doctorCombo.Location = new System.Drawing.Point(380, 167);
            this.doctorCombo.Name = "doctorCombo";
            this.doctorCombo.Size = new System.Drawing.Size(280, 24);
            this.doctorCombo.TabIndex = 4;
            // 
            // dateLabel
            // 
            this.dateLabel.AutoSize = true;
            this.dateLabel.Location = new System.Drawing.Point(250, 220);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(36, 16);
            this.dateLabel.TabIndex = 5;
            this.dateLabel.Text = "Date";
            // 
            // appointmentDatePicker
            // 
            this.appointmentDatePicker.Location = new System.Drawing.Point(380, 215);
            this.appointmentDatePicker.Name = "appointmentDatePicker";
            this.appointmentDatePicker.Size = new System.Drawing.Size(280, 22);
            this.appointmentDatePicker.TabIndex = 6;
            // 
            // timeLabel
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new System.Drawing.Point(250, 270);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(38, 16);
            this.timeLabel.TabIndex = 7;
            this.timeLabel.Text = "Time";
            // 
            // timeField
            // 
            this.timeField.BorderRadius = 6;
            this.timeField.Location = new System.Drawing.Point(380, 262);
            this.timeField.Name = "timeField";
            this.timeField.Size = new System.Drawing.Size(280, 36);
            this.timeField.TabIndex = 8;
            // 
            // submitButton
            // 
            this.submitButton.Location = new System.Drawing.Point(380, 330);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(160, 42);
            this.submitButton.TabIndex = 9;
            this.submitButton.Text = "Submit Request";
            this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 10;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // RequestAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.submitButton);
            this.Controls.Add(this.timeField);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.appointmentDatePicker);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.doctorCombo);
            this.Controls.Add(this.doctorLabel);
            this.Controls.Add(this.petCombo);
            this.Controls.Add(this.petLabel);
            this.Controls.Add(this.titleLabel);
            this.Name = "RequestAppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Request Appointment";
            this.Load += new System.EventHandler(this.RequestAppointmentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label petLabel;
        private System.Windows.Forms.ComboBox petCombo;
        private System.Windows.Forms.Label doctorLabel;
        private System.Windows.Forms.ComboBox doctorCombo;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.DateTimePicker appointmentDatePicker;
        private System.Windows.Forms.Label timeLabel;
        private Guna.UI2.WinForms.Guna2TextBox timeField;
        private Guna.UI2.WinForms.Guna2GradientButton submitButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}