namespace VeterinarianManagement.Views
{
    partial class PrescriptionForm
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
            this.prescriptionsGrid = new System.Windows.Forms.DataGridView();
            this.recordIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.medicineField = new Guna.UI2.WinForms.Guna2TextBox();
            this.dosageField = new Guna.UI2.WinForms.Guna2TextBox();
            this.instructionsField = new Guna.UI2.WinForms.Guna2TextBox();
            this.durationField = new Guna.UI2.WinForms.Guna2TextBox();
            this.prescriptionDatePicker = new System.Windows.Forms.DateTimePicker();
            this.statusCombo = new System.Windows.Forms.ComboBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.cancelRxButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.prescriptionsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(300, 28);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Prescription Management";
            // 
            // prescriptionsGrid
            // 
            this.prescriptionsGrid.Location = new System.Drawing.Point(12, 45);
            this.prescriptionsGrid.Name = "prescriptionsGrid";
            this.prescriptionsGrid.RowHeadersWidth = 51;
            this.prescriptionsGrid.Size = new System.Drawing.Size(870, 250);
            this.prescriptionsGrid.TabIndex = 1;
            this.prescriptionsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.prescriptionsGrid_CellClick);
            // 
            // recordIdField
            // 
            this.recordIdField.BorderRadius = 6;
            this.recordIdField.Location = new System.Drawing.Point(12, 310);
            this.recordIdField.Name = "recordIdField";
            this.recordIdField.PlaceholderText = "Medical Record Id";
            this.recordIdField.Size = new System.Drawing.Size(150, 36);
            this.recordIdField.TabIndex = 2;
            // 
            // medicineField
            // 
            this.medicineField.BorderRadius = 6;
            this.medicineField.Location = new System.Drawing.Point(180, 310);
            this.medicineField.Name = "medicineField";
            this.medicineField.PlaceholderText = "Medicine";
            this.medicineField.Size = new System.Drawing.Size(180, 36);
            this.medicineField.TabIndex = 3;
            // 
            // dosageField
            // 
            this.dosageField.BorderRadius = 6;
            this.dosageField.Location = new System.Drawing.Point(380, 310);
            this.dosageField.Name = "dosageField";
            this.dosageField.PlaceholderText = "Dosage";
            this.dosageField.Size = new System.Drawing.Size(150, 36);
            this.dosageField.TabIndex = 4;
            // 
            // instructionsField
            // 
            this.instructionsField.BorderRadius = 6;
            this.instructionsField.Location = new System.Drawing.Point(12, 360);
            this.instructionsField.Name = "instructionsField";
            this.instructionsField.PlaceholderText = "Instructions";
            this.instructionsField.Size = new System.Drawing.Size(518, 36);
            this.instructionsField.TabIndex = 5;
            // 
            // durationField
            // 
            this.durationField.BorderRadius = 6;
            this.durationField.Location = new System.Drawing.Point(550, 310);
            this.durationField.Name = "durationField";
            this.durationField.PlaceholderText = "Days";
            this.durationField.Size = new System.Drawing.Size(100, 36);
            this.durationField.TabIndex = 6;
            // 
            // prescriptionDatePicker
            // 
            this.prescriptionDatePicker.Location = new System.Drawing.Point(550, 360);
            this.prescriptionDatePicker.Name = "prescriptionDatePicker";
            this.prescriptionDatePicker.Size = new System.Drawing.Size(200, 22);
            this.prescriptionDatePicker.TabIndex = 7;
            // 
            // statusCombo
            // 
            this.statusCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusCombo.FormattingEnabled = true;
            this.statusCombo.Location = new System.Drawing.Point(670, 310);
            this.statusCombo.Name = "statusCombo";
            this.statusCombo.Size = new System.Drawing.Size(120, 24);
            this.statusCombo.TabIndex = 8;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 410);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 36);
            this.addButton.TabIndex = 9;
            this.addButton.Text = "Add";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.Location = new System.Drawing.Point(110, 410);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(90, 36);
            this.updateButton.TabIndex = 10;
            this.updateButton.Text = "Update";
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // cancelRxButton
            // 
            this.cancelRxButton.Location = new System.Drawing.Point(210, 410);
            this.cancelRxButton.Name = "cancelRxButton";
            this.cancelRxButton.Size = new System.Drawing.Size(100, 36);
            this.cancelRxButton.TabIndex = 11;
            this.cancelRxButton.Text = "Cancel";
            this.cancelRxButton.Click += new System.EventHandler(this.cancelRxButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 12;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // PrescriptionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.cancelRxButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.statusCombo);
            this.Controls.Add(this.prescriptionDatePicker);
            this.Controls.Add(this.durationField);
            this.Controls.Add(this.instructionsField);
            this.Controls.Add(this.dosageField);
            this.Controls.Add(this.medicineField);
            this.Controls.Add(this.recordIdField);
            this.Controls.Add(this.prescriptionsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "PrescriptionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prescriptions";
            this.Load += new System.EventHandler(this.PrescriptionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.prescriptionsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView prescriptionsGrid;
        private Guna.UI2.WinForms.Guna2TextBox recordIdField;
        private Guna.UI2.WinForms.Guna2TextBox medicineField;
        private Guna.UI2.WinForms.Guna2TextBox dosageField;
        private Guna.UI2.WinForms.Guna2TextBox instructionsField;
        private Guna.UI2.WinForms.Guna2TextBox durationField;
        private System.Windows.Forms.DateTimePicker prescriptionDatePicker;
        private System.Windows.Forms.ComboBox statusCombo;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton cancelRxButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}