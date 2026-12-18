namespace VeterinarianManagement.Views
{
    partial class MyAppointmentsForm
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
            this.appointmentsGrid = new System.Windows.Forms.DataGridView();
            this.statusLabel = new System.Windows.Forms.Label();
            this.statusCombo = new System.Windows.Forms.ComboBox();
            this.updateStatusButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.healthCheckupButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.appointmentsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(300, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "My Appointments";
            // 
            // appointmentsGrid
            // 
            this.appointmentsGrid.Location = new System.Drawing.Point(12, 50);
            this.appointmentsGrid.Name = "appointmentsGrid";
            this.appointmentsGrid.RowHeadersWidth = 51;
            this.appointmentsGrid.Size = new System.Drawing.Size(870, 420);
            this.appointmentsGrid.TabIndex = 1;
            this.appointmentsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.appointmentsGrid_CellClick);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(12, 490);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(44, 16);
            this.statusLabel.TabIndex = 2;
            this.statusLabel.Text = "Status";
            // 
            // statusCombo
            // 
            this.statusCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusCombo.FormattingEnabled = true;
            this.statusCombo.Location = new System.Drawing.Point(70, 487);
            this.statusCombo.Name = "statusCombo";
            this.statusCombo.Size = new System.Drawing.Size(180, 24);
            this.statusCombo.TabIndex = 3;
            // 
            // updateStatusButton
            // 
            this.updateStatusButton.Location = new System.Drawing.Point(270, 480);
            this.updateStatusButton.Name = "updateStatusButton";
            this.updateStatusButton.Size = new System.Drawing.Size(140, 36);
            this.updateStatusButton.TabIndex = 4;
            this.updateStatusButton.Text = "Update Status";
            this.updateStatusButton.Click += new System.EventHandler(this.updateStatusButton_Click);
            // 
            // healthCheckupButton
            // 
            this.healthCheckupButton.Location = new System.Drawing.Point(430, 480);
            this.healthCheckupButton.Name = "healthCheckupButton";
            this.healthCheckupButton.Size = new System.Drawing.Size(200, 36);
            this.healthCheckupButton.TabIndex = 5;
            this.healthCheckupButton.Text = "Open Health Checkup";
            this.healthCheckupButton.Click += new System.EventHandler(this.healthCheckupButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 6;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // MyAppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.healthCheckupButton);
            this.Controls.Add(this.updateStatusButton);
            this.Controls.Add(this.statusCombo);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.appointmentsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "MyAppointmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Appointments";
            this.Load += new System.EventHandler(this.MyAppointmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.appointmentsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView appointmentsGrid;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox statusCombo;
        private Guna.UI2.WinForms.Guna2GradientButton updateStatusButton;
        private Guna.UI2.WinForms.Guna2GradientButton healthCheckupButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}