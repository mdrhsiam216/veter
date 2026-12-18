using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class PetOwnerRegisterForm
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
            this.titleLabel = new Label();
            this.nameLabel = new Label();
            this.nameTextBox = new TextBox();
            this.passwordLabel = new Label();
            this.passwordTextBox = new TextBox();
            this.emailLabel = new Label();
            this.emailTextBox = new TextBox();
            this.phoneLabel = new Label();
            this.phoneTextBox = new TextBox();
            this.securityAnswerLabel = new Label();
            this.securityAnswerTextBox = new TextBox();
            this.registerButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(300, 40);
            this.titleLabel.Text = "Register Pet Owner";
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new Point(280, 100);
            this.nameLabel.Text = "Name";
            this.nameTextBox.Location = new Point(280, 118);
            this.nameTextBox.Size = new Size(340, 23);
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new Point(280, 155);
            this.passwordLabel.Text = "Password";
            this.passwordTextBox.Location = new Point(280, 173);
            this.passwordTextBox.Size = new Size(340, 23);
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new Point(280, 210);
            this.emailLabel.Text = "Email";
            this.emailTextBox.Location = new Point(280, 228);
            this.emailTextBox.Size = new Size(340, 23);
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Location = new Point(280, 265);
            this.phoneLabel.Text = "Phone";
            this.phoneTextBox.Location = new Point(280, 283);
            this.phoneTextBox.Size = new Size(340, 23);
            // 
            this.securityAnswerLabel.AutoSize = true;
            this.securityAnswerLabel.Location = new Point(280, 320);
            this.securityAnswerLabel.Text = "Security Answer";
            this.securityAnswerTextBox.Location = new Point(280, 338);
            this.securityAnswerTextBox.Size = new Size(340, 23);
            // 
            StylePrimary(this.registerButton);
            this.registerButton.Location = new Point(280, 390);
            this.registerButton.Size = new Size(160, 45);
            this.registerButton.Text = "Register";
            this.registerButton.Click += new EventHandler(this.registerButton_Click);
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(460, 390);
            this.backButton.Size = new Size(160, 45);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.securityAnswerTextBox);
            this.Controls.Add(this.securityAnswerLabel);
            this.Controls.Add(this.phoneTextBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PetOwnerRegisterForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Register Pet Owner";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void StylePrimary(Guna.UI2.WinForms.Guna2GradientButton btn)
        {
            btn.BorderRadius = 8;
            btn.FillColor = Color.DarkSeaGreen;
            btn.FillColor2 = Color.CadetBlue;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private Label titleLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label securityAnswerLabel;
        private TextBox securityAnswerTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton registerButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}