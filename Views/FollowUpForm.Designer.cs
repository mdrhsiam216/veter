namespace VeterinarianManagement.Views
{
    partial class FollowUpForm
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
            this.loadPendingButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.petIdSearchField = new Guna.UI2.WinForms.Guna2TextBox();
            this.loadByPetButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.followUpGrid = new System.Windows.Forms.DataGridView();
            this.recordIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.petIdField = new Guna.UI2.WinForms.Guna2TextBox();
            this.treatmentField = new Guna.UI2.WinForms.Guna2TextBox();
            this.followUpDatePicker = new System.Windows.Forms.DateTimePicker();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.followUpGrid)).BeginInit();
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
            this.titleLabel.Text = "Follow-up Schedule";
            // 
            // loadPendingButton
            // 
            this.loadPendingButton.Location = new System.Drawing.Point(12, 45);
            this.loadPendingButton.Name = "loadPendingButton";
            this.loadPendingButton.Size = new System.Drawing.Size(180, 36);
            this.loadPendingButton.TabIndex = 1;
            this.loadPendingButton.Text = "Load Pending";
            this.loadPendingButton.Click += new System.EventHandler(this.loadPendingButton_Click);
            // 
            // petIdSearchField
            // 
            this.petIdSearchField.BorderRadius = 6;
            this.petIdSearchField.Location = new System.Drawing.Point(210, 45);
            this.petIdSearchField.Name = "petIdSearchField";
            this.petIdSearchField.PlaceholderText = "Pet Id";
            this.petIdSearchField.Size = new System.Drawing.Size(120, 36);
            this.petIdSearchField.TabIndex = 2;
            // 
            // loadByPetButton
            // 
            this.loadByPetButton.Location = new System.Drawing.Point(340, 45);
            this.loadByPetButton.Name = "loadByPetButton";
            this.loadByPetButton.Size = new System.Drawing.Size(150, 36);
            this.loadByPetButton.TabIndex = 3;
            this.loadByPetButton.Text = "Load By Pet";
            this.loadByPetButton.Click += new System.EventHandler(this.loadByPetButton_Click);
            // 
            // followUpGrid
            // 
            this.followUpGrid.Location = new System.Drawing.Point(12, 90);
            this.followUpGrid.Name = "followUpGrid";
            this.followUpGrid.RowHeadersWidth = 51;
            this.followUpGrid.Size = new System.Drawing.Size(870, 280);
            this.followUpGrid.TabIndex = 4;
            this.followUpGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.followUpGrid_CellClick);
            // 
            // recordIdField
            // 
            this.recordIdField.BorderRadius = 6;
            this.recordIdField.Location = new System.Drawing.Point(12, 390);
            this.recordIdField.Name = "recordIdField";
            this.recordIdField.PlaceholderText = "Record Id";
            this.recordIdField.Size = new System.Drawing.Size(120, 36);
            this.recordIdField.TabIndex = 5;
            // 
            // petIdField
            // 
            this.petIdField.BorderRadius = 6;
            this.petIdField.Location = new System.Drawing.Point(150, 390);
            this.petIdField.Name = "petIdField";
            this.petIdField.PlaceholderText = "Pet Id";
            this.petIdField.Size = new System.Drawing.Size(120, 36);
            this.petIdField.TabIndex = 6;
            // 
            // treatmentField
            // 
            this.treatmentField.BorderRadius = 6;
            this.treatmentField.Location = new System.Drawing.Point(290, 390);
            this.treatmentField.Name = "treatmentField";
            this.treatmentField.PlaceholderText = "Recommendations / Treatment";
            this.treatmentField.Size = new System.Drawing.Size(400, 36);
            this.treatmentField.TabIndex = 7;
            // 
            // followUpDatePicker
            // 
            this.followUpDatePicker.Location = new System.Drawing.Point(12, 440);
            this.followUpDatePicker.Name = "followUpDatePicker";
            this.followUpDatePicker.Size = new System.Drawing.Size(250, 22);
            this.followUpDatePicker.TabIndex = 8;
            // 
            // updateButton
            // 
            this.updateButton.Location = new System.Drawing.Point(280, 435);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(160, 36);
            this.updateButton.TabIndex = 9;
            this.updateButton.Text = "Update Follow-up";
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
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
            // FollowUpForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.followUpDatePicker);
            this.Controls.Add(this.treatmentField);
            this.Controls.Add(this.petIdField);
            this.Controls.Add(this.recordIdField);
            this.Controls.Add(this.followUpGrid);
            this.Controls.Add(this.loadByPetButton);
            this.Controls.Add(this.petIdSearchField);
            this.Controls.Add(this.loadPendingButton);
            this.Controls.Add(this.titleLabel);
            this.Name = "FollowUpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Follow-up Schedule";
            this.Load += new System.EventHandler(this.FollowUpForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.followUpGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private Guna.UI2.WinForms.Guna2GradientButton loadPendingButton;
        private Guna.UI2.WinForms.Guna2TextBox petIdSearchField;
        private Guna.UI2.WinForms.Guna2GradientButton loadByPetButton;
        private System.Windows.Forms.DataGridView followUpGrid;
        private Guna.UI2.WinForms.Guna2TextBox recordIdField;
        private Guna.UI2.WinForms.Guna2TextBox petIdField;
        private Guna.UI2.WinForms.Guna2TextBox treatmentField;
        private System.Windows.Forms.DateTimePicker followUpDatePicker;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}