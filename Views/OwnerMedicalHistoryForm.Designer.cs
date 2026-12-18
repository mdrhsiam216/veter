namespace VeterinarianManagement.Views
{
    partial class OwnerMedicalHistoryForm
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
            this.historyGrid = new System.Windows.Forms.DataGridView();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.historyGrid)).BeginInit();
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
            this.titleLabel.Text = "Medical History (Read Only)";
            // 
            // historyGrid
            // 
            this.historyGrid.Location = new System.Drawing.Point(12, 55);
            this.historyGrid.Name = "historyGrid";
            this.historyGrid.RowHeadersWidth = 51;
            this.historyGrid.Size = new System.Drawing.Size(870, 470);
            this.historyGrid.TabIndex = 1;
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
            // OwnerMedicalHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.historyGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "OwnerMedicalHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medical History";
            this.Load += new System.EventHandler(this.OwnerMedicalHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.historyGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView historyGrid;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}