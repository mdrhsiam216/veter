namespace VeterinarianManagement.Views
{
    partial class ForgotPassword
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.backLabel = new System.Windows.Forms.Label();
            this.submitButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.rePassField = new Guna.UI2.WinForms.Guna2TextBox();
            this.newPassField = new Guna.UI2.WinForms.Guna2TextBox();
            this.securityAnswerField = new Guna.UI2.WinForms.Guna2TextBox();
            this.nameField = new Guna.UI2.WinForms.Guna2TextBox();
            this.rePassLabel = new System.Windows.Forms.Label();
            this.newPassLabel = new System.Windows.Forms.Label();
            this.securityLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.backLabel);
            this.Panel1.Controls.Add(this.submitButton);
            this.Panel1.Controls.Add(this.rePassField);
            this.Panel1.Controls.Add(this.newPassField);
            this.Panel1.Controls.Add(this.securityAnswerField);
            this.Panel1.Controls.Add(this.nameField);
            this.Panel1.Controls.Add(this.rePassLabel);
            this.Panel1.Controls.Add(this.newPassLabel);
            this.Panel1.Controls.Add(this.securityLabel);
            this.Panel1.Controls.Add(this.nameLabel);
            this.Panel1.Controls.Add(this.titleLabel);
            this.Panel1.Location = new System.Drawing.Point(150, 50);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(500, 400);
            this.Panel1.TabIndex = 0;
            // 
            // backLabel
            // 
            this.backLabel.AutoSize = true;
            this.backLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backLabel.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.backLabel.Location = new System.Drawing.Point(340, 355);
            this.backLabel.Name = "backLabel";
            this.backLabel.Size = new System.Drawing.Size(120, 23);
            this.backLabel.TabIndex = 10;
            this.backLabel.Text = "Back to Login";
            this.backLabel.Click += new System.EventHandler(this.backLabel_Click);
            // 
            // submitButton
            // 
            this.submitButton.BorderRadius = 8;
            this.submitButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.submitButton.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(160)))), ((int)(((byte)(120)))));
            this.submitButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.submitButton.ForeColor = System.Drawing.Color.White;
            this.submitButton.Location = new System.Drawing.Point(150, 340);
            this.submitButton.Name = "submitButton";
            this.submitButton.Size = new System.Drawing.Size(180, 42);
            this.submitButton.TabIndex = 9;
            this.submitButton.Text = "Reset Password";
            this.submitButton.Click += new System.EventHandler(this.submitButton_Click);
            // 
            // rePassField
            // 
            this.rePassField.BorderRadius = 6;
            this.rePassField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.rePassField.DefaultText = "";
            this.rePassField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rePassField.Location = new System.Drawing.Point(200, 275);
            this.rePassField.Name = "rePassField";
            this.rePassField.PasswordChar = '*';
            this.rePassField.PlaceholderText = "Retype new password";
            this.rePassField.SelectedText = "";
            this.rePassField.Size = new System.Drawing.Size(280, 36);
            this.rePassField.TabIndex = 8;
            // 
            // newPassField
            // 
            this.newPassField.BorderRadius = 6;
            this.newPassField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.newPassField.DefaultText = "";
            this.newPassField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.newPassField.Location = new System.Drawing.Point(200, 220);
            this.newPassField.Name = "newPassField";
            this.newPassField.PasswordChar = '*';
            this.newPassField.PlaceholderText = "New password";
            this.newPassField.SelectedText = "";
            this.newPassField.Size = new System.Drawing.Size(280, 36);
            this.newPassField.TabIndex = 7;
            // 
            // securityAnswerField
            // 
            this.securityAnswerField.BorderRadius = 6;
            this.securityAnswerField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.securityAnswerField.DefaultText = "";
            this.securityAnswerField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.securityAnswerField.Location = new System.Drawing.Point(200, 165);
            this.securityAnswerField.Name = "securityAnswerField";
            this.securityAnswerField.PlaceholderText = "Security answer";
            this.securityAnswerField.SelectedText = "";
            this.securityAnswerField.Size = new System.Drawing.Size(280, 36);
            this.securityAnswerField.TabIndex = 6;
            // 
            // nameField
            // 
            this.nameField.BorderRadius = 6;
            this.nameField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nameField.DefaultText = "";
            this.nameField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameField.Location = new System.Drawing.Point(200, 110);
            this.nameField.Name = "nameField";
            this.nameField.PlaceholderText = "Name";
            this.nameField.SelectedText = "";
            this.nameField.Size = new System.Drawing.Size(280, 36);
            this.nameField.TabIndex = 5;
            // 
            // rePassLabel
            // 
            this.rePassLabel.AutoSize = true;
            this.rePassLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rePassLabel.ForeColor = System.Drawing.Color.White;
            this.rePassLabel.Location = new System.Drawing.Point(40, 282);
            this.rePassLabel.Name = "rePassLabel";
            this.rePassLabel.Size = new System.Drawing.Size(141, 20);
            this.rePassLabel.TabIndex = 4;
            this.rePassLabel.Text = "Retype Password";
            // 
            // newPassLabel
            // 
            this.newPassLabel.AutoSize = true;
            this.newPassLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.newPassLabel.ForeColor = System.Drawing.Color.White;
            this.newPassLabel.Location = new System.Drawing.Point(40, 227);
            this.newPassLabel.Name = "newPassLabel";
            this.newPassLabel.Size = new System.Drawing.Size(112, 20);
            this.newPassLabel.TabIndex = 3;
            this.newPassLabel.Text = "New Password";
            // 
            // securityLabel
            // 
            this.securityLabel.AutoSize = true;
            this.securityLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.securityLabel.ForeColor = System.Drawing.Color.White;
            this.securityLabel.Location = new System.Drawing.Point(40, 172);
            this.securityLabel.Name = "securityLabel";
            this.securityLabel.Size = new System.Drawing.Size(124, 20);
            this.securityLabel.TabIndex = 2;
            this.securityLabel.Text = "Security Answer";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.nameLabel.ForeColor = System.Drawing.Color.White;
            this.nameLabel.Location = new System.Drawing.Point(40, 117);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(52, 20);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "Name";
            // 
            // titleLabel
            // 
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Honeydew;
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(500, 60);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Forgot Password";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ForgotPassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Forgot Password";
            this.Load += new System.EventHandler(this.ForgotPassword_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel Panel1;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label securityLabel;
        private System.Windows.Forms.Label newPassLabel;
        private System.Windows.Forms.Label rePassLabel;
        private Guna.UI2.WinForms.Guna2TextBox nameField;
        private Guna.UI2.WinForms.Guna2TextBox securityAnswerField;
        private Guna.UI2.WinForms.Guna2TextBox newPassField;
        private Guna.UI2.WinForms.Guna2TextBox rePassField;
        private Guna.UI2.WinForms.Guna2GradientButton submitButton;
        private System.Windows.Forms.Label backLabel;
    }
}