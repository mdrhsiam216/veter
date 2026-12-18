using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Views
{
    public partial class ForgotPassword : Form
    {
        public ForgotPassword()
        {
            InitializeComponent();
        }

        private void ForgotPassword_Load(object sender, EventArgs e)
        {
            Panel1.BackColor = Color.FromArgb(70, 0, 0, 0);

            int radius = 25;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(Panel1.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(Panel1.Width - radius, Panel1.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, Panel1.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            Panel1.Region = new Region(path);

            newPassField.PasswordChar = '*';
            rePassField.PasswordChar = '*';
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            string name = nameField.Text.Trim();
            string securityAnswer = securityAnswerField.Text.Trim();
            string newPassword = newPassField.Text;
            string rePassword = rePassField.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(securityAnswer) ||
                string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(rePassword))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != rePassword)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                SqlDbDataAccess sda = new SqlDbDataAccess();
                SqlCommand cmd = sda.GetQuery("SELECT SecurityAnswer FROM Users WHERE Name=@name");
                cmd.Parameters.AddWithValue("@name", name);
                cmd.CommandType = CommandType.Text;
                cmd.Connection.Open();
                object dbAnswerObj = cmd.ExecuteScalar();
                cmd.Connection.Close();

                if (dbAnswerObj == null)
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string dbAnswer = dbAnswerObj.ToString();
                if (!string.Equals(dbAnswer.Trim(), securityAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Security answer does not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SqlCommand updateCmd = sda.GetQuery("UPDATE Users SET Password=@password WHERE Name=@name");
                updateCmd.Parameters.AddWithValue("@password", newPassword);
                updateCmd.Parameters.AddWithValue("@name", name);
                updateCmd.CommandType = CommandType.Text;
                updateCmd.Connection.Open();
                int rows = updateCmd.ExecuteNonQuery();
                updateCmd.Connection.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    new Login().Show();
                    DestroyHandle();
                }
                else
                {
                    MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backLabel_Click(object sender, EventArgs e)
        {
            new Login().Show();
            DestroyHandle();
        }
    }
}