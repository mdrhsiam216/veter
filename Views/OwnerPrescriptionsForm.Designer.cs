namespace VeterinarianManagement.Views
{
    partial class OwnerPrescriptionsForm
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
            this.prescriptionsGrid = new System.Windows.Forms.DataGridView();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.prescriptionsGrid)).BeginInit();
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
            this.titleLabel.Text = "Prescriptions (Read Only)";
            // 
            // prescriptionsGrid
            // 
            this.prescriptionsGrid.Location = new System.Drawing.Point(12, 55);
            this.prescriptionsGrid.Name = "prescriptionsGrid";
            this.prescriptionsGrid.RowHeadersWidth = 51;
            this.prescriptionsGrid.Size = new System.Drawing.Size(870, 470);
            this.prescriptionsGrid.TabIndex = 1;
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
            // OwnerPrescriptionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.prescriptionsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "OwnerPrescriptionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prescriptions";
            this.Load += new System.EventHandler(this.OwnerPrescriptionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.prescriptionsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView prescriptionsGrid;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}