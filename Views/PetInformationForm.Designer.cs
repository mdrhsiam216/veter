namespace VeterinarianManagement.Views
{
    partial class PetInformationForm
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
            this.searchField = new Guna.UI2.WinForms.Guna2TextBox();
            this.searchButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.resultsGrid = new System.Windows.Forms.DataGridView();
            this.detailsLabel = new System.Windows.Forms.Label();
            this.petIdInfo = new System.Windows.Forms.Label();
            this.petNameInfo = new System.Windows.Forms.Label();
            this.petTypeInfo = new System.Windows.Forms.Label();
            this.breedInfo = new System.Windows.Forms.Label();
            this.ageInfo = new System.Windows.Forms.Label();
            this.genderInfo = new System.Windows.Forms.Label();
            this.ownerNameInfo = new System.Windows.Forms.Label();
            this.ownerPhoneInfo = new System.Windows.Forms.Label();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 12);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(250, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Pet Information";
            // 
            // searchField
            // 
            this.searchField.BorderRadius = 6;
            this.searchField.Location = new System.Drawing.Point(12, 50);
            this.searchField.Name = "searchField";
            this.searchField.PlaceholderText = "Pet ID or Name";
            this.searchField.Size = new System.Drawing.Size(300, 36);
            this.searchField.TabIndex = 1;
            // 
            // searchButton
            // 
            this.searchButton.Location = new System.Drawing.Point(330, 50);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(100, 36);
            this.searchButton.TabIndex = 2;
            this.searchButton.Text = "Search";
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // resultsGrid
            // 
            this.resultsGrid.Location = new System.Drawing.Point(12, 95);
            this.resultsGrid.Name = "resultsGrid";
            this.resultsGrid.RowHeadersWidth = 51;
            this.resultsGrid.Size = new System.Drawing.Size(520, 430);
            this.resultsGrid.TabIndex = 3;
            this.resultsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.resultsGrid_CellClick);
            // 
            // detailsLabel
            // 
            this.detailsLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.detailsLabel.ForeColor = System.Drawing.Color.Teal;
            this.detailsLabel.Location = new System.Drawing.Point(550, 95);
            this.detailsLabel.Name = "detailsLabel";
            this.detailsLabel.Size = new System.Drawing.Size(320, 25);
            this.detailsLabel.TabIndex = 4;
            this.detailsLabel.Text = "Selected Pet Details";
            // 
            // petIdInfo
            // 
            this.petIdInfo.Location = new System.Drawing.Point(550, 130);
            this.petIdInfo.Name = "petIdInfo";
            this.petIdInfo.Size = new System.Drawing.Size(320, 23);
            this.petIdInfo.TabIndex = 5;
            this.petIdInfo.Text = "Pet Id:";
            // 
            // petNameInfo
            // 
            this.petNameInfo.Location = new System.Drawing.Point(550, 160);
            this.petNameInfo.Name = "petNameInfo";
            this.petNameInfo.Size = new System.Drawing.Size(320, 23);
            this.petNameInfo.TabIndex = 6;
            this.petNameInfo.Text = "Name:";
            // 
            // petTypeInfo
            // 
            this.petTypeInfo.Location = new System.Drawing.Point(550, 190);
            this.petTypeInfo.Name = "petTypeInfo";
            this.petTypeInfo.Size = new System.Drawing.Size(320, 23);
            this.petTypeInfo.TabIndex = 7;
            this.petTypeInfo.Text = "Type:";
            // 
            // breedInfo
            // 
            this.breedInfo.Location = new System.Drawing.Point(550, 220);
            this.breedInfo.Name = "breedInfo";
            this.breedInfo.Size = new System.Drawing.Size(320, 23);
            this.breedInfo.TabIndex = 8;
            this.breedInfo.Text = "Breed:";
            // 
            // ageInfo
            // 
            this.ageInfo.Location = new System.Drawing.Point(550, 250);
            this.ageInfo.Name = "ageInfo";
            this.ageInfo.Size = new System.Drawing.Size(320, 23);
            this.ageInfo.TabIndex = 9;
            this.ageInfo.Text = "Age:";
            // 
            // genderInfo
            // 
            this.genderInfo.Location = new System.Drawing.Point(550, 280);
            this.genderInfo.Name = "genderInfo";
            this.genderInfo.Size = new System.Drawing.Size(320, 23);
            this.genderInfo.TabIndex = 10;
            this.genderInfo.Text = "Gender:";
            // 
            // ownerNameInfo
            // 
            this.ownerNameInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.ownerNameInfo.Location = new System.Drawing.Point(550, 330);
            this.ownerNameInfo.Name = "ownerNameInfo";
            this.ownerNameInfo.Size = new System.Drawing.Size(320, 23);
            this.ownerNameInfo.TabIndex = 11;
            this.ownerNameInfo.Text = "Owner:";
            // 
            // ownerPhoneInfo
            // 
            this.ownerPhoneInfo.Location = new System.Drawing.Point(550, 360);
            this.ownerPhoneInfo.Name = "ownerPhoneInfo";
            this.ownerPhoneInfo.Size = new System.Drawing.Size(320, 23);
            this.ownerPhoneInfo.TabIndex = 12;
            this.ownerPhoneInfo.Text = "Phone:";
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 13;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // PetInformationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.ownerPhoneInfo);
            this.Controls.Add(this.ownerNameInfo);
            this.Controls.Add(this.genderInfo);
            this.Controls.Add(this.ageInfo);
            this.Controls.Add(this.breedInfo);
            this.Controls.Add(this.petTypeInfo);
            this.Controls.Add(this.petNameInfo);
            this.Controls.Add(this.petIdInfo);
            this.Controls.Add(this.detailsLabel);
            this.Controls.Add(this.resultsGrid);
            this.Controls.Add(this.searchButton);
            this.Controls.Add(this.searchField);
            this.Controls.Add(this.titleLabel);
            this.Name = "PetInformationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pet Information";
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private Guna.UI2.WinForms.Guna2TextBox searchField;
        private Guna.UI2.WinForms.Guna2GradientButton searchButton;
        private System.Windows.Forms.DataGridView resultsGrid;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.Label petIdInfo;
        private System.Windows.Forms.Label petNameInfo;
        private System.Windows.Forms.Label petTypeInfo;
        private System.Windows.Forms.Label breedInfo;
        private System.Windows.Forms.Label ageInfo;
        private System.Windows.Forms.Label genderInfo;
        private System.Windows.Forms.Label ownerNameInfo;
        private System.Windows.Forms.Label ownerPhoneInfo;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}