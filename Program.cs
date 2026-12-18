using System;
using System.Windows.Forms;
using VeterinarianManagement.Views;

namespace VeterinarianManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SplashScreen());
            Application.Exit();
        }
    }
}