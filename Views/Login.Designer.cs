namespace VeterinarianManagement.Views
{
    partial class Login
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
            this.registerLabel = new System.Windows.Forms.Label();
            this.forgotPassLabel = new System.Windows.Forms.Label();
            this.loginButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.passField = new Guna.UI2.WinForms.Guna2TextBox();
            this.nameField = new Guna.UI2.WinForms.Guna2TextBox();
            this.passLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.registerLabel);
            this.Panel1.Controls.Add(this.forgotPassLabel);
            this.Panel1.Controls.Add(this.loginButton);
            this.Panel1.Controls.Add(this.passField);
            this.Panel1.Controls.Add(this.nameField);
            this.Panel1.Controls.Add(this.passLabel);
            this.Panel1.Controls.Add(this.nameLabel);
            this.Panel1.Controls.Add(this.titleLabel);
            this.Panel1.Location = new System.Drawing.Point(150, 60);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(500, 380);
            this.Panel1.TabIndex = 0;
            // 
            // registerLabel
            // 
            this.registerLabel.AutoSize = true;
            this.registerLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registerLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.registerLabel.ForeColor = System.Drawing.Color.PaleTurquoise;
            this.registerLabel.Location = new System.Drawing.Point(285, 330);
            this.registerLabel.Name = "registerLabel";
            this.registerLabel.Size = new System.Drawing.Size(79, 23);
            this.registerLabel.TabIndex = 7;
            this.registerLabel.Text = "Register";
            this.registerLabel.Click += new System.EventHandler(this.registerLabel_Click);
            // 
            // forgotPassLabel
            // 
            this.forgotPassLabel.AutoSize = true;
            this.forgotPassLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.forgotPassLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.forgotPassLabel.ForeColor = System.Drawing.Color.LightGreen;
            this.forgotPassLabel.Location = new System.Drawing.Point(310, 210);
            this.forgotPassLabel.Name = "forgotPassLabel";
            this.forgotPassLabel.Size = new System.Drawing.Size(131, 20);
            this.forgotPassLabel.TabIndex = 6;
            this.forgotPassLabel.Text = "Forgot Password?";
            this.forgotPassLabel.Click += new System.EventHandler(this.forgotPassLabel_Click);
            // 
            // loginButton
            // 
            this.loginButton.BorderRadius = 8;
            this.loginButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.loginButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.loginButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.loginButton.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.loginButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.loginButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.loginButton.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(160)))), ((int)(((byte)(120)))));
            this.loginButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.Location = new System.Drawing.Point(150, 250);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(200, 45);
            this.loginButton.TabIndex = 5;
            this.loginButton.Text = "Login";
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // passField
            // 
            this.passField.BorderRadius = 6;
            this.passField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passField.DefaultText = "";
            this.passField.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.passField.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.passField.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passField.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passField.FocusedState.BorderColor = System.Drawing.Color.SeaGreen;
            this.passField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passField.HoverState.BorderColor = System.Drawing.Color.MediumSeaGreen;
            this.passField.Location = new System.Drawing.Point(150, 165);
            this.passField.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.passField.Name = "passField";
            this.passField.PasswordChar = '*';
            this.passField.PlaceholderText = "Password";
            this.passField.SelectedText = "";
            this.passField.Size = new System.Drawing.Size(280, 36);
            this.passField.TabIndex = 4;
            // 
            // nameField
            // 
            this.nameField.BorderRadius = 6;
            this.nameField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nameField.DefaultText = "";
            this.nameField.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.nameField.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.nameField.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.nameField.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.nameField.FocusedState.BorderColor = System.Drawing.Color.SeaGreen;
            this.nameField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameField.HoverState.BorderColor = System.Drawing.Color.MediumSeaGreen;
            this.nameField.Location = new System.Drawing.Point(150, 105);
            this.nameField.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nameField.Name = "nameField";
            this.nameField.PlaceholderText = "Username";
            this.nameField.SelectedText = "";
            this.nameField.Size = new System.Drawing.Size(280, 36);
            this.nameField.TabIndex = 3;
            // 
            // passLabel
            // 
            this.passLabel.AutoSize = true;
            this.passLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.passLabel.ForeColor = System.Drawing.Color.White;
            this.passLabel.Location = new System.Drawing.Point(55, 170);
            this.passLabel.Name = "passLabel";
            this.passLabel.Size = new System.Drawing.Size(91, 23);
            this.passLabel.TabIndex = 2;
            this.passLabel.Text = "Password";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.nameLabel.ForeColor = System.Drawing.Color.White;
            this.nameLabel.Location = new System.Drawing.Point(55, 110);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(59, 23);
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
            this.titleLabel.Text = "Login";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(100)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login - Veterinarian Management";
            this.Load += new System.EventHandler(this.Login_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel Panel1;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label passLabel;
        private Guna.UI2.WinForms.Guna2TextBox nameField;
        private Guna.UI2.WinForms.Guna2TextBox passField;
        private Guna.UI2.WinForms.Guna2GradientButton loginButton;
        private System.Windows.Forms.Label forgotPassLabel;
        private System.Windows.Forms.Label registerLabel;
    }
}