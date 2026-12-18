using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace VeterinarianManagement.Views
{
    internal static class FormUiHelper
    {
        public static readonly Color Teal = Color.FromArgb(22, 160, 133);
        public static readonly Color TealLight = Color.FromArgb(208, 235, 230);

        public static void StyleTealButton(Guna2GradientButton btn)
        {
            btn.FillColor = Teal;
            btn.FillColor2 = Color.FromArgb(39, 174, 96);
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BorderRadius = 8;
        }

        public static void ConfigureGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(182, 224, 216);
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(99, 191, 173);
            grid.AlternatingRowsDefaultCellStyle.BackColor = TealLight;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Teal;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
        }
    }
}