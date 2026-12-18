namespace VeterinarianManagement.Views
{
    partial class Register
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
            this.registerButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.roleComboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.phoneField = new Guna.UI2.WinForms.Guna2TextBox();
            this.emailField = new Guna.UI2.WinForms.Guna2TextBox();
            this.securityAnswerField = new Guna.UI2.WinForms.Guna2TextBox();
            this.retypePassField = new Guna.UI2.WinForms.Guna2TextBox();
            this.passField = new Guna.UI2.WinForms.Guna2TextBox();
            this.nameField = new Guna.UI2.WinForms.Guna2TextBox();
            this.roleLabel = new System.Windows.Forms.Label();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.securityLabel = new System.Windows.Forms.Label();
            this.retypeLabel = new System.Windows.Forms.Label();
            this.passLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.AutoScroll = true;
            this.Panel1.Controls.Add(this.backLabel);
            this.Panel1.Controls.Add(this.registerButton);
            this.Panel1.Controls.Add(this.roleComboBox);
            this.Panel1.Controls.Add(this.phoneField);
            this.Panel1.Controls.Add(this.emailField);
            this.Panel1.Controls.Add(this.securityAnswerField);
            this.Panel1.Controls.Add(this.retypePassField);
            this.Panel1.Controls.Add(this.passField);
            this.Panel1.Controls.Add(this.nameField);
            this.Panel1.Controls.Add(this.roleLabel);
            this.Panel1.Controls.Add(this.phoneLabel);
            this.Panel1.Controls.Add(this.emailLabel);
            this.Panel1.Controls.Add(this.securityLabel);
            this.Panel1.Controls.Add(this.retypeLabel);
            this.Panel1.Controls.Add(this.passLabel);
            this.Panel1.Controls.Add(this.nameLabel);
            this.Panel1.Controls.Add(this.titleLabel);
            this.Panel1.Location = new System.Drawing.Point(120, 30);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(560, 430);
            this.Panel1.TabIndex = 0;
            // 
            // backLabel
            // 
            this.backLabel.AutoSize = true;
            this.backLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.backLabel.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.backLabel.Location = new System.Drawing.Point(400, 390);
            this.backLabel.Name = "backLabel";
            this.backLabel.Size = new System.Drawing.Size(120, 23);
            this.backLabel.TabIndex = 16;
            this.backLabel.Text = "Back to Login";
            this.backLabel.Click += new System.EventHandler(this.backLabel_Click);
            // 
            // registerButton
            // 
            this.registerButton.BorderRadius = 8;
            this.registerButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.registerButton.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(160)))), ((int)(((byte)(120)))));
            this.registerButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.registerButton.ForeColor = System.Drawing.Color.White;
            this.registerButton.Location = new System.Drawing.Point(190, 375);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(180, 42);
            this.registerButton.TabIndex = 15;
            this.registerButton.Text = "Register";
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // roleComboBox
            // 
            this.roleComboBox.BackColor = System.Drawing.Color.Transparent;
            this.roleComboBox.BorderRadius = 6;
            this.roleComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.roleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleComboBox.FocusedColor = System.Drawing.Color.SeaGreen;
            this.roleComboBox.FocusedState.BorderColor = System.Drawing.Color.SeaGreen;
            this.roleComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roleComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.roleComboBox.ItemHeight = 30;
            this.roleComboBox.Items.AddRange(new object[] {
            "PetOwner"});
            this.roleComboBox.Location = new System.Drawing.Point(200, 325);
            this.roleComboBox.Name = "roleComboBox";
            this.roleComboBox.Size = new System.Drawing.Size(300, 36);
            this.roleComboBox.TabIndex = 14;
            // 
            // phoneField
            // 
            this.phoneField.BorderRadius = 6;
            this.phoneField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.phoneField.DefaultText = "";
            this.phoneField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.phoneField.Location = new System.Drawing.Point(200, 280);
            this.phoneField.Name = "phoneField";
            this.phoneField.PlaceholderText = "Phone";
            this.phoneField.SelectedText = "";
            this.phoneField.Size = new System.Drawing.Size(300, 36);
            this.phoneField.TabIndex = 13;
            // 
            // emailField
            // 
            this.emailField.BorderRadius = 6;
            this.emailField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.emailField.DefaultText = "";
            this.emailField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.emailField.Location = new System.Drawing.Point(200, 235);
            this.emailField.Name = "emailField";
            this.emailField.PlaceholderText = "Email";
            this.emailField.SelectedText = "";
            this.emailField.Size = new System.Drawing.Size(300, 36);
            this.emailField.TabIndex = 12;
            // 
            // securityAnswerField
            // 
            this.securityAnswerField.BorderRadius = 6;
            this.securityAnswerField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.securityAnswerField.DefaultText = "";
            this.securityAnswerField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.securityAnswerField.Location = new System.Drawing.Point(200, 190);
            this.securityAnswerField.Name = "securityAnswerField";
            this.securityAnswerField.PlaceholderText = "Security answer";
            this.securityAnswerField.SelectedText = "";
            this.securityAnswerField.Size = new System.Drawing.Size(300, 36);
            this.securityAnswerField.TabIndex = 11;
            // 
            // retypePassField
            // 
            this.retypePassField.BorderRadius = 6;
            this.retypePassField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.retypePassField.DefaultText = "";
            this.retypePassField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.retypePassField.Location = new System.Drawing.Point(200, 145);
            this.retypePassField.Name = "retypePassField";
            this.retypePassField.PasswordChar = '*';
            this.retypePassField.PlaceholderText = "Retype password";
            this.retypePassField.SelectedText = "";
            this.retypePassField.Size = new System.Drawing.Size(300, 36);
            this.retypePassField.TabIndex = 10;
            // 
            // passField
            // 
            this.passField.BorderRadius = 6;
            this.passField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passField.DefaultText = "";
            this.passField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passField.Location = new System.Drawing.Point(200, 100);
            this.passField.Name = "passField";
            this.passField.PasswordChar = '*';
            this.passField.PlaceholderText = "Password";
            this.passField.SelectedText = "";
            this.passField.Size = new System.Drawing.Size(300, 36);
            this.passField.TabIndex = 9;
            // 
            // nameField
            // 
            this.nameField.BorderRadius = 6;
            this.nameField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nameField.DefaultText = "";
            this.nameField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameField.Location = new System.Drawing.Point(200, 55);
            this.nameField.Name = "nameField";
            this.nameField.PlaceholderText = "Name";
            this.nameField.SelectedText = "";
            this.nameField.Size = new System.Drawing.Size(300, 36);
            this.nameField.TabIndex = 8;
            // 
            // roleLabel
            // 
            this.roleLabel.AutoSize = true;
            this.roleLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.roleLabel.ForeColor = System.Drawing.Color.White;
            this.roleLabel.Location = new System.Drawing.Point(50, 332);
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Size = new System.Drawing.Size(42, 20);
            this.roleLabel.TabIndex = 7;
            this.roleLabel.Text = "Role";
            // 
            // phoneLabel
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.phoneLabel.ForeColor = System.Drawing.Color.White;
            this.phoneLabel.Location = new System.Drawing.Point(50, 287);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(56, 20);
            this.phoneLabel.TabIndex = 6;
            this.phoneLabel.Text = "Phone";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.emailLabel.ForeColor = System.Drawing.Color.White;
            this.emailLabel.Location = new System.Drawing.Point(50, 242);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(50, 20);
            this.emailLabel.TabIndex = 5;
            this.emailLabel.Text = "Email";
            // 
            // securityLabel
            // 
            this.securityLabel.AutoSize = true;
            this.securityLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.securityLabel.ForeColor = System.Drawing.Color.White;
            this.securityLabel.Location = new System.Drawing.Point(50, 197);
            this.securityLabel.Name = "securityLabel";
            this.securityLabel.Size = new System.Drawing.Size(124, 20);
            this.securityLabel.TabIndex = 4;
            this.securityLabel.Text = "Security Answer";
            // 
            // retypeLabel
            // 
            this.retypeLabel.AutoSize = true;
            this.retypeLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.retypeLabel.ForeColor = System.Drawing.Color.White;
            this.retypeLabel.Location = new System.Drawing.Point(50, 152);
            this.retypeLabel.Name = "retypeLabel";
            this.retypeLabel.Size = new System.Drawing.Size(124, 20);
            this.retypeLabel.TabIndex = 3;
            this.retypeLabel.Text = "Retype Password";
            // 
            // passLabel
            // 
            this.passLabel.AutoSize = true;
            this.passLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passLabel.ForeColor = System.Drawing.Color.White;
            this.passLabel.Location = new System.Drawing.Point(50, 107);
            this.passLabel.Name = "passLabel";
            this.passLabel.Size = new System.Drawing.Size(76, 20);
            this.passLabel.TabIndex = 2;
            this.passLabel.Text = "Password";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.nameLabel.ForeColor = System.Drawing.Color.White;
            this.nameLabel.Location = new System.Drawing.Point(50, 62);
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
            this.titleLabel.Size = new System.Drawing.Size(560, 45);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Register";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Register";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Register - Veterinarian Management";
            this.Load += new System.EventHandler(this.Register_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel Panel1;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label passLabel;
        private System.Windows.Forms.Label retypeLabel;
        private System.Windows.Forms.Label securityLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.Label roleLabel;
        private Guna.UI2.WinForms.Guna2TextBox nameField;
        private Guna.UI2.WinForms.Guna2TextBox passField;
        private Guna.UI2.WinForms.Guna2TextBox retypePassField;
        private Guna.UI2.WinForms.Guna2TextBox securityAnswerField;
        private Guna.UI2.WinForms.Guna2TextBox emailField;
        private Guna.UI2.WinForms.Guna2TextBox phoneField;
        private Guna.UI2.WinForms.Guna2ComboBox roleComboBox;
        private Guna.UI2.WinForms.Guna2GradientButton registerButton;
        private System.Windows.Forms.Label backLabel;
    }
}