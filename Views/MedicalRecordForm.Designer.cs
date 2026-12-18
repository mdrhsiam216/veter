namespace VeterinarianManagement.Views
{
    partial class MedicalRecordForm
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
            this.searchField = new Guna.UI2.WinForms.Guna2TextBox();
            this.searchButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.recordsGrid = new System.Windows.Forms.DataGridView();
            this.recordIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.petIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.appointmentIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.doctorIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.diagnosisField = new Guna.UI2.WinForms.Guna2TextBox();
            this.treatmentField = new Guna.UI2.WinForms.Guna2TextBox();
            this.visitDatePicker = new System.Windows.Forms.DateTimePicker();
            this.followUpDatePicker = new System.Windows.Forms.DateTimePicker();
            this.statusCombo = new System.Windows.Forms.ComboBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.cancelButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.prescriptionsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(250, 28);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Medical Records";
            // 
            // searchField
            // 
            this.searchField.BorderRadius = 6;
            this.searchField.Location = new System.Drawing.Point(12, 42);
            this.searchField.Name = "searchField";
            this.searchField.PlaceholderText = "Search keyword";
            this.searchField.Size = new System.Drawing.Size(220, 36);
            this.searchField.TabIndex = 1;
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(240, 42);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(90, 36);
            this.searchButton.TabIndex = 2;
            this.searchButton.Text = "Search";
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // recordsGrid
            // 
            this.recordsGrid.Location = new System.Drawing.Point(12, 85);
            this.recordsGrid.Name = "recordsGrid";
            this.recordsGrid.RowHeadersWidth = 51;
            this.recordsGrid.Size = new System.Drawing.Size(870, 220);
            this.recordsGrid.TabIndex = 3;
            this.recordsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.recordsGrid_CellClick);
            // 
            // recordIdField
            // 
            this.recordIdField.BorderRadius = 6;
            this.recordIdField.Location = new System.Drawing.Point(12, 320);
            this.recordIdField.Name = "recordIdField";
            this.recordIdField.PlaceholderText = "Record Id";
            this.recordIdField.Size = new System.Drawing.Size(100, 36);
            this.recordIdField.TabIndex = 4;
            // 
            // petIdField
            // 
            this.petIdField.BorderRadius = 6;
            this.petIdField.Location = new System.Drawing.Point(120, 320);
            this.petIdField.Name = "petIdField";
            this.petIdField.PlaceholderText = "Pet Id";
            this.petIdField.Size = new System.Drawing.Size(100, 36);
            this.petIdField.TabIndex = 5;
            // 
            // appointmentIdField
            // 
            this.appointmentIdField.BorderRadius = 6;
            this.appointmentIdField.Location = new System.Drawing.Point(230, 320);
            this.appointmentIdField.Name = "appointmentIdField";
            this.appointmentIdField.PlaceholderText = "Appt Id";
            this.appointmentIdField.Size = new System.Drawing.Size(100, 36);
            this.appointmentIdField.TabIndex = 6;
            // 
            // doctorIdField
            // 
            this.doctorIdField.BorderRadius = 6;
            this.doctorIdField.Location = new System.Drawing.Point(340, 320);
            this.doctorIdField.Name = "doctorIdField";
            this.doctorIdField.PlaceholderText = "Doctor Id";
            this.doctorIdField.Size = new System.Drawing.Size(100, 36);
            this.doctorIdField.TabIndex = 7;
            // 
            // diagnosisField
            // 
            this.diagnosisField.BorderRadius = 6;
            this.diagnosisField.Location = new System.Drawing.Point(12, 370);
            this.diagnosisField.Name = "diagnosisField";
            this.diagnosisField.PlaceholderText = "Diagnosis";
            this.diagnosisField.Size = new System.Drawing.Size(420, 36);
            this.diagnosisField.TabIndex = 8;
            // 
            // treatmentField
            // 
            this.treatmentField.BorderRadius = 6;
            this.treatmentField.Location = new System.Drawing.Point(450, 370);
            this.treatmentField.Name = "treatmentField";
            this.treatmentField.PlaceholderText = "Treatment";
            this.treatmentField.Size = new System.Drawing.Size(432, 36);
            this.treatmentField.TabIndex = 9;
            // 
            // visitDatePicker
            // 
            this.visitDatePicker.Location = new System.Drawing.Point(12, 420);
            this.visitDatePicker.Name = "visitDatePicker";
            this.visitDatePicker.Size = new System.Drawing.Size(200, 22);
            this.visitDatePicker.TabIndex = 10;
            // 
            // followUpDatePicker
            // 
            this.followUpDatePicker.Location = new System.Drawing.Point(230, 420);
            this.followUpDatePicker.Name = "followUpDatePicker";
            this.followUpDatePicker.Size = new System.Drawing.Size(200, 22);
            this.followUpDatePicker.TabIndex = 11;
            // 
            // statusCombo
            // 
            this.statusCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusCombo.FormattingEnabled = true;
            this.statusCombo.Location = new System.Drawing.Point(450, 418);
            this.statusCombo.Name = "statusCombo";
            this.statusCombo.Size = new System.Drawing.Size(150, 24);
            this.statusCombo.TabIndex = 12;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 460);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 36);
            this.addButton.TabIndex = 13;
            this.addButton.Text = "Add";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.Location = new System.Drawing.Point(110, 460);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(90, 36);
            this.updateButton.TabIndex = 14;
            this.updateButton.Text = "Update";
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(210, 460);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(110, 36);
            this.cancelButton.TabIndex = 15;
            this.cancelButton.Text = "Soft Cancel";
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // prescriptionsButton
            // 
            this.prescriptionsButton.Location = new System.Drawing.Point(330, 460);
            this.prescriptionsButton.Name = "prescriptionsButton";
            this.prescriptionsButton.Size = new System.Drawing.Size(180, 36);
            this.prescriptionsButton.TabIndex = 16;
            this.prescriptionsButton.Text = "Open Prescriptions";
            this.prescriptionsButton.Click += new System.EventHandler(this.prescriptionsButton_Click);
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
            // MedicalRecordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.prescriptionsButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.statusCombo);
            this.Controls.Add(this.followUpDatePicker);
            this.Controls.Add(this.visitDatePicker);
            this.Controls.Add(this.treatmentField);
            this.Controls.Add(this.diagnosisField);
            this.Controls.Add(this.doctorIdField);
            this.Controls.Add(this.appointmentIdField);
            this.Controls.Add(this.petIdField);
            this.Controls.Add(this.recordIdField);
            this.Controls.Add(this.recordsGrid);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.searchField);
            this.Controls.Add(this.titleLabel);
            this.Name = "MedicalRecordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medical Records";
            this.Load += new System.EventHandler(this.MedicalRecordForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.recordsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private Guna.UI2.WinForms.Guna2TextBox searchField;
        private Guna.UI2.WinForms.Guna2GradientButton searchButton;
        private System.Windows.Forms.DataGridView recordsGrid;
        private Guna.UI2.WinForms.Guna2TextBox recordIdField;
        private Guna.UI2.WinForms.Guna2TextBox petIdField;
        private Guna.UI2.WinForms.Guna2TextBox appointmentIdField;
        private Guna.UI2.WinForms.Guna2TextBox doctorIdField;
        private Guna.UI2.WinForms.Guna2TextBox diagnosisField;
        private Guna.UI2.WinForms.Guna2TextBox treatmentField;
        private System.Windows.Forms.DateTimePicker visitDatePicker;
        private System.Windows.Forms.DateTimePicker followUpDatePicker;
        private System.Windows.Forms.ComboBox statusCombo;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton cancelButton;
        private Guna.UI2.WinForms.Guna2GradientButton prescriptionsButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}