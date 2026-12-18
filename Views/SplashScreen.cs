using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Assets", "SplashScreen.jpg");
                if (File.Exists(imagePath))
                    BackgroundImage = Image.FromFile(imagePath);
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(1);
            if (progressBar1.Value >= 100)
            {
                timer1.Stop();
                this.Hide();
                Login loginForm = new Login();
                loginForm.Show();
            }
        }
    }
}