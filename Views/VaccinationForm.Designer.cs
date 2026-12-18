namespace VeterinarianManagement.Views
{
    partial class VaccinationForm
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
            this.vaccinationsGrid = new System.Windows.Forms.DataGridView();
            this.petIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.doctorIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.vaccineField = new Guna.UI2.WinForms.Guna2TextBox();
            this.vaccinationDatePicker = new System.Windows.Forms.DateTimePicker();
            this.nextDueDatePicker = new System.Windows.Forms.DateTimePicker();
            this.statusCombo = new System.Windows.Forms.ComboBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.cancelButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.vaccinationsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(320, 28);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Vaccination Management";
            // 
            // vaccinationsGrid
            // 
            this.vaccinationsGrid.Location = new System.Drawing.Point(12, 45);
            this.vaccinationsGrid.Name = "vaccinationsGrid";
            this.vaccinationsGrid.RowHeadersWidth = 51;
            this.vaccinationsGrid.Size = new System.Drawing.Size(870, 250);
            this.vaccinationsGrid.TabIndex = 1;
            this.vaccinationsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.vaccinationsGrid_CellClick);
            // 
            // petIdField
            // 
            this.petIdField.BorderRadius = 6;
            this.petIdField.Location = new System.Drawing.Point(12, 310);
            this.petIdField.Name = "petIdField";
            this.petIdField.PlaceholderText = "Pet Id";
            this.petIdField.Size = new System.Drawing.Size(120, 36);
            this.petIdField.TabIndex = 2;
            // 
            // doctorIdField
            // 
            this.doctorIdField.BorderRadius = 6;
            this.doctorIdField.Location = new System.Drawing.Point(150, 310);
            this.doctorIdField.Name = "doctorIdField";
            this.doctorIdField.PlaceholderText = "Doctor Id";
            this.doctorIdField.Size = new System.Drawing.Size(120, 36);
            this.doctorIdField.TabIndex = 3;
            // 
            // vaccineField
            // 
            this.vaccineField.BorderRadius = 6;
            this.vaccineField.Location = new System.Drawing.Point(290, 310);
            this.vaccineField.Name = "vaccineField";
            this.vaccineField.PlaceholderText = "Vaccine Name";
            this.vaccineField.Size = new System.Drawing.Size(250, 36);
            this.vaccineField.TabIndex = 4;
            // 
            // vaccinationDatePicker
            // 
            this.vaccinationDatePicker.Location = new System.Drawing.Point(12, 360);
            this.vaccinationDatePicker.Name = "vaccinationDatePicker";
            this.vaccinationDatePicker.Size = new System.Drawing.Size(200, 22);
            this.vaccinationDatePicker.TabIndex = 5;
            // 
            // nextDueDatePicker
            // 
            this.nextDueDatePicker.Location = new System.Drawing.Point(230, 360);
            this.nextDueDatePicker.Name = "nextDueDatePicker";
            this.nextDueDatePicker.Size = new System.Drawing.Size(200, 22);
            this.nextDueDatePicker.TabIndex = 6;
            // 
            // statusCombo
            // 
            this.statusCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusCombo.FormattingEnabled = true;
            this.statusCombo.Location = new System.Drawing.Point(560, 310);
            this.statusCombo.Name = "statusCombo";
            this.statusCombo.Size = new System.Drawing.Size(120, 24);
            this.statusCombo.TabIndex = 7;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(12, 410);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 36);
            this.addButton.TabIndex = 8;
            this.addButton.Text = "Add";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.Location = new System.Drawing.Point(110, 410);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(90, 36);
            this.updateButton.TabIndex = 9;
            this.updateButton.Text = "Update";
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(210, 410);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(100, 36);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 11;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // VaccinationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.statusCombo);
            this.Controls.Add(this.nextDueDatePicker);
            this.Controls.Add(this.vaccinationDatePicker);
            this.Controls.Add(this.vaccineField);
            this.Controls.Add(this.doctorIdField);
            this.Controls.Add(this.petIdField);
            this.Controls.Add(this.vaccinationsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "VaccinationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vaccinations";
            this.Load += new System.EventHandler(this.VaccinationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vaccinationsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView vaccinationsGrid;
        private Guna.UI2.WinForms.Guna2TextBox petIdField;
        private Guna.UI2.WinForms.Guna2TextBox doctorIdField;
        private Guna.UI2.WinForms.Guna2TextBox vaccineField;
        private System.Windows.Forms.DateTimePicker vaccinationDatePicker;
        private System.Windows.Forms.DateTimePicker nextDueDatePicker;
        private System.Windows.Forms.ComboBox statusCombo;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton cancelButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}