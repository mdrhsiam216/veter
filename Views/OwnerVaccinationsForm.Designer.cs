namespace VeterinarianManagement.Views
{
    partial class OwnerVaccinationsForm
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
            this.vaccinationsGrid = new System.Windows.Forms.DataGridView();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.vaccinationsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(350, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Vaccinations (Read Only)";
            // 
            // vaccinationsGrid
            // 
            this.vaccinationsGrid.Location = new System.Drawing.Point(12, 55);
            this.vaccinationsGrid.Name = "vaccinationsGrid";
            this.vaccinationsGrid.RowHeadersWidth = 51;
            this.vaccinationsGrid.Size = new System.Drawing.Size(870, 470);
            this.vaccinationsGrid.TabIndex = 1;
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 2;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // OwnerVaccinationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.vaccinationsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "OwnerVaccinationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vaccinations";
            this.Load += new System.EventHandler(this.OwnerVaccinationsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vaccinationsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView vaccinationsGrid;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}