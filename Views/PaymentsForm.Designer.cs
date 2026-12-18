using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeterinarianManagement.Views
{
    partial class PaymentsForm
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
            this.paymentsGrid = new DataGridView();
            this.ownerLabel = new Label();
            this.ownerComboBox = new ComboBox();
            this.petLabel = new Label();
            this.petComboBox = new ComboBox();
            this.amountLabel = new Label();
            this.amountTextBox = new TextBox();
            this.paymentDateLabel = new Label();
            this.paymentDatePicker = new DateTimePicker();
            this.noteLabel = new Label();
            this.noteTextBox = new TextBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.deleteButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.paymentsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.DarkSlateGray;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Payments";
            // 
            this.paymentsGrid.AllowUserToAddRows = false;
            this.paymentsGrid.AllowUserToDeleteRows = false;
            this.paymentsGrid.BackgroundColor = Color.White;
            this.paymentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.paymentsGrid.Location = new Point(20, 45);
            this.paymentsGrid.MultiSelect = false;
            this.paymentsGrid.ReadOnly = true;
            this.paymentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.paymentsGrid.Size = new Size(860, 220);
            this.paymentsGrid.SelectionChanged += new EventHandler(this.paymentsGrid_SelectionChanged);
            // 
            this.ownerLabel.AutoSize = true;
            this.ownerLabel.Location = new Point(20, 285);
            this.ownerLabel.Text = "Owner";
            this.ownerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ownerComboBox.Location = new Point(20, 303);
            this.ownerComboBox.Size = new Size(200, 23);
            // 
            this.petLabel.AutoSize = true;
            this.petLabel.Location = new Point(240, 285);
            this.petLabel.Text = "Pet";
            this.petComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.petComboBox.Location = new Point(240, 303);
            this.petComboBox.Size = new Size(200, 23);
            // 
            this.amountLabel.AutoSize = true;
            this.amountLabel.Location = new Point(460, 285);
            this.amountLabel.Text = "Amount";
            this.amountTextBox.Location = new Point(460, 303);
            this.amountTextBox.Size = new Size(100, 23);
            // 
            this.paymentDateLabel.AutoSize = true;
            this.paymentDateLabel.Location = new Point(580, 285);
            this.paymentDateLabel.Text = "Payment Date";
            this.paymentDatePicker.Location = new Point(580, 303);
            this.paymentDatePicker.Size = new Size(160, 23);
            // 
            this.noteLabel.AutoSize = true;
            this.noteLabel.Location = new Point(20, 340);
            this.noteLabel.Text = "Note";
            this.noteTextBox.Location = new Point(20, 358);
            this.noteTextBox.Size = new Size(720, 23);
            // 
            StylePrimary(this.addButton);
            this.addButton.Location = new Point(20, 410);
            this.addButton.Size = new Size(110, 40);
            this.addButton.Text = "Add";
            this.addButton.Click += new EventHandler(this.addButton_Click);
            // 
            StylePrimary(this.updateButton);
            this.updateButton.Location = new Point(140, 410);
            this.updateButton.Size = new Size(110, 40);
            this.updateButton.Text = "Update";
            this.updateButton.Click += new EventHandler(this.updateButton_Click);
            // 
            StylePrimary(this.deleteButton);
            this.deleteButton.Location = new Point(260, 410);
            this.deleteButton.Size = new Size(110, 40);
            this.deleteButton.Text = "Delete";
            this.deleteButton.Click += new EventHandler(this.deleteButton_Click);
            // 
            StylePrimary(this.backButton);
            this.backButton.Location = new Point(750, 540);
            this.backButton.Size = new Size(130, 40);
            this.backButton.Text = "Back";
            this.backButton.Click += new EventHandler(this.backButton_Click);
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(232, 245, 240);
            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.deleteButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.noteTextBox);
            this.Controls.Add(this.noteLabel);
            this.Controls.Add(this.paymentDatePicker);
            this.Controls.Add(this.paymentDateLabel);
            this.Controls.Add(this.amountTextBox);
            this.Controls.Add(this.amountLabel);
            this.Controls.Add(this.petComboBox);
            this.Controls.Add(this.petLabel);
            this.Controls.Add(this.ownerComboBox);
            this.Controls.Add(this.ownerLabel);
            this.Controls.Add(this.paymentsGrid);
            this.Controls.Add(this.titleLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PaymentsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Payments";
            this.Load += new EventHandler(this.PaymentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.paymentsGrid)).EndInit();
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
        private DataGridView paymentsGrid;
        private Label ownerLabel;
        private ComboBox ownerComboBox;
        private Label petLabel;
        private ComboBox petComboBox;
        private Label amountLabel;
        private TextBox amountTextBox;
        private Label paymentDateLabel;
        private DateTimePicker paymentDatePicker;
        private Label noteLabel;
        private TextBox noteTextBox;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton deleteButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}