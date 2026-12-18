namespace VeterinarianManagement.Views
{
    partial class VeterinarianDashboard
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
            this.infoPanel = new System.Windows.Forms.Panel();
            this.doctorNameLabel = new System.Windows.Forms.Label();
            this.doctorIdLabel = new System.Windows.Forms.Label();
            this.specializationLabel = new System.Windows.Forms.Label();
            this.totalAppointmentsLabel = new System.Windows.Forms.Label();
            this.pendingAppointmentsLabel = new System.Windows.Forms.Label();
            this.completedAppointmentsLabel = new System.Windows.Forms.Label();
            this.menuPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.myProfileButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.myAppointmentsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.petInfoButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.healthCheckupButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.medicalRecordsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.prescriptionsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.vaccinationsButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.followUpButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.logoutButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.infoPanel.SuspendLayout();
            this.menuPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(160)))), ((int)(((byte)(133)))));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(900, 45);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Veterinarian Dashboard";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // infoPanel
            // 
            this.infoPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.infoPanel.Controls.Add(this.doctorNameLabel);
            this.infoPanel.Controls.Add(this.doctorIdLabel);
            this.infoPanel.Controls.Add(this.specializationLabel);
            this.infoPanel.Controls.Add(this.totalAppointmentsLabel);
            this.infoPanel.Controls.Add(this.pendingAppointmentsLabel);
            this.infoPanel.Controls.Add(this.completedAppointmentsLabel);
            this.infoPanel.Location = new System.Drawing.Point(30, 55);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Size = new System.Drawing.Size(280, 480);
            this.infoPanel.TabIndex = 1;
            // 
            // doctorNameLabel
            // 
            this.doctorNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.doctorNameLabel.Location = new System.Drawing.Point(10, 15);
            this.doctorNameLabel.Name = "doctorNameLabel";
            this.doctorNameLabel.Size = new System.Drawing.Size(260, 25);
            this.doctorNameLabel.TabIndex = 0;
            this.doctorNameLabel.Text = "Doctor:";
            // 
            // doctorIdLabel
            // 
            this.doctorIdLabel.Location = new System.Drawing.Point(10, 50);
            this.doctorIdLabel.Name = "doctorIdLabel";
            this.doctorIdLabel.Size = new System.Drawing.Size(260, 23);
            this.doctorIdLabel.TabIndex = 1;
            this.doctorIdLabel.Text = "Doctor ID:";
            // 
            // specializationLabel
            // 
            this.specializationLabel.Location = new System.Drawing.Point(10, 85);
            this.specializationLabel.Name = "specializationLabel";
            this.specializationLabel.Size = new System.Drawing.Size(260, 40);
            this.specializationLabel.TabIndex = 2;
            this.specializationLabel.Text = "Specialization:";
            // 
            // totalAppointmentsLabel
            // 
            this.totalAppointmentsLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.totalAppointmentsLabel.Location = new System.Drawing.Point(10, 150);
            this.totalAppointmentsLabel.Name = "totalAppointmentsLabel";
            this.totalAppointmentsLabel.Size = new System.Drawing.Size(260, 23);
            this.totalAppointmentsLabel.TabIndex = 3;
            this.totalAppointmentsLabel.Text = "Total:";
            // 
            // pendingAppointmentsLabel
            // 
            this.pendingAppointmentsLabel.Location = new System.Drawing.Point(10, 185);
            this.pendingAppointmentsLabel.Name = "pendingAppointmentsLabel";
            this.pendingAppointmentsLabel.Size = new System.Drawing.Size(260, 23);
            this.pendingAppointmentsLabel.TabIndex = 4;
            this.pendingAppointmentsLabel.Text = "Pending:";
            // 
            // completedAppointmentsLabel
            // 
            this.completedAppointmentsLabel.Location = new System.Drawing.Point(10, 220);
            this.completedAppointmentsLabel.Name = "completedAppointmentsLabel";
            this.completedAppointmentsLabel.Size = new System.Drawing.Size(260, 23);
            this.completedAppointmentsLabel.TabIndex = 5;
            this.completedAppointmentsLabel.Text = "Completed:";
            // 
            // menuPanel
            // 
            this.menuPanel.Controls.Add(this.myProfileButton);
            this.menuPanel.Controls.Add(this.myAppointmentsButton);
            this.menuPanel.Controls.Add(this.petInfoButton);
            this.menuPanel.Controls.Add(this.healthCheckupButton);
            this.menuPanel.Controls.Add(this.medicalRecordsButton);
            this.menuPanel.Controls.Add(this.prescriptionsButton);
            this.menuPanel.Controls.Add(this.vaccinationsButton);
            this.menuPanel.Controls.Add(this.followUpButton);
            this.menuPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menuPanel.Location = new System.Drawing.Point(350, 55);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(520, 480);
            this.menuPanel.TabIndex = 2;
            // 
            // myProfileButton
            // 
            this.myProfileButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.myProfileButton.Name = "myProfileButton";
            this.myProfileButton.Size = new System.Drawing.Size(500, 40);
            this.myProfileButton.TabIndex = 0;
            this.myProfileButton.Text = "1. My Profile";
            this.myProfileButton.Click += new System.EventHandler(this.myProfileButton_Click);
            // 
            // myAppointmentsButton
            // 
            this.myAppointmentsButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.myAppointmentsButton.Name = "myAppointmentsButton";
            this.myAppointmentsButton.Size = new System.Drawing.Size(500, 40);
            this.myAppointmentsButton.TabIndex = 1;
            this.myAppointmentsButton.Text = "2. My Appointments";
            this.myAppointmentsButton.Click += new System.EventHandler(this.myAppointmentsButton_Click);
            // 
            // petInfoButton
            // 
            this.petInfoButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.petInfoButton.Name = "petInfoButton";
            this.petInfoButton.Size = new System.Drawing.Size(500, 40);
            this.petInfoButton.TabIndex = 2;
            this.petInfoButton.Text = "3. Pet Information";
            this.petInfoButton.Click += new System.EventHandler(this.petInfoButton_Click);
            // 
            // healthCheckupButton
            // 
            this.healthCheckupButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.healthCheckupButton.Name = "healthCheckupButton";
            this.healthCheckupButton.Size = new System.Drawing.Size(500, 40);
            this.healthCheckupButton.TabIndex = 3;
            this.healthCheckupButton.Text = "4. Health Checkup";
            this.healthCheckupButton.Click += new System.EventHandler(this.healthCheckupButton_Click);
            // 
            // medicalRecordsButton
            // 
            this.medicalRecordsButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.medicalRecordsButton.Name = "medicalRecordsButton";
            this.medicalRecordsButton.Size = new System.Drawing.Size(500, 40);
            this.medicalRecordsButton.TabIndex = 4;
            this.medicalRecordsButton.Text = "5. Medical Records";
            this.medicalRecordsButton.Click += new System.EventHandler(this.medicalRecordsButton_Click);
            // 
            // prescriptionsButton
            // 
            this.prescriptionsButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.prescriptionsButton.Name = "prescriptionsButton";
            this.prescriptionsButton.Size = new System.Drawing.Size(500, 40);
            this.prescriptionsButton.TabIndex = 5;
            this.prescriptionsButton.Text = "6. Prescription Management";
            this.prescriptionsButton.Click += new System.EventHandler(this.prescriptionsButton_Click);
            // 
            // vaccinationsButton
            // 
            this.vaccinationsButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.vaccinationsButton.Name = "vaccinationsButton";
            this.vaccinationsButton.Size = new System.Drawing.Size(500, 40);
            this.vaccinationsButton.TabIndex = 6;
            this.vaccinationsButton.Text = "7. Vaccination Management";
            this.vaccinationsButton.Click += new System.EventHandler(this.vaccinationsButton_Click);
            // 
            // followUpButton
            // 
            this.followUpButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.followUpButton.Name = "followUpButton";
            this.followUpButton.Size = new System.Drawing.Size(500, 40);
            this.followUpButton.TabIndex = 7;
            this.followUpButton.Text = "8. Follow-up Schedule";
            this.followUpButton.Click += new System.EventHandler(this.followUpButton_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.logoutButton.Location = new System.Drawing.Point(690, 545);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(180, 40);
            this.logoutButton.TabIndex = 3;
            this.logoutButton.Text = "Logout";
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // VeterinarianDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.logoutButton);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.infoPanel);
            this.Controls.Add(this.titleLabel);
            this.Name = "VeterinarianDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Veterinarian Dashboard";
            this.Load += new System.EventHandler(this.VeterinarianDashboard_Load);
            this.infoPanel.ResumeLayout(false);
            this.menuPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel infoPanel;
        private System.Windows.Forms.Label doctorNameLabel;
        private System.Windows.Forms.Label doctorIdLabel;
        private System.Windows.Forms.Label specializationLabel;
        private System.Windows.Forms.Label totalAppointmentsLabel;
        private System.Windows.Forms.Label pendingAppointmentsLabel;
        private System.Windows.Forms.Label completedAppointmentsLabel;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private Guna.UI2.WinForms.Guna2GradientButton myProfileButton;
        private Guna.UI2.WinForms.Guna2GradientButton myAppointmentsButton;
        private Guna.UI2.WinForms.Guna2GradientButton petInfoButton;
        private Guna.UI2.WinForms.Guna2GradientButton healthCheckupButton;
        private Guna.UI2.WinForms.Guna2GradientButton medicalRecordsButton;
        private Guna.UI2.WinForms.Guna2GradientButton prescriptionsButton;
        private Guna.UI2.WinForms.Guna2GradientButton vaccinationsButton;
        private Guna.UI2.WinForms.Guna2GradientButton followUpButton;
        private Guna.UI2.WinForms.Guna2GradientButton logoutButton;
    }
}