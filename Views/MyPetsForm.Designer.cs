namespace VeterinarianManagement.Views
{
    partial class MyPetsForm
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
            this.petsGrid = new System.Windows.Forms.DataGridView();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameField = new Guna.UI2.WinForms.Guna2TextBox();
            this.petTypeLabel = new System.Windows.Forms.Label();
            this.petTypeField = new Guna.UI2.WinForms.Guna2TextBox();
            this.breedLabel = new System.Windows.Forms.Label();
            this.breedField = new Guna.UI2.WinForms.Guna2TextBox();
            this.ageLabel = new System.Windows.Forms.Label();
            this.ageField = new Guna.UI2.WinForms.Guna2TextBox();
            this.genderLabel = new System.Windows.Forms.Label();
            this.genderCombo = new System.Windows.Forms.ComboBox();
            this.addButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.updateButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.clearButton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.backButton = new Guna.UI2.WinForms.Guna2GradientButton();
            ((System.ComponentModel.ISupportInitialize)(this.petsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.Teal;
            this.titleLabel.Location = new System.Drawing.Point(12, 9);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(300, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "My Pets";
            // 
            // petsGrid
            // 
            this.petsGrid.Location = new System.Drawing.Point(12, 50);
            this.petsGrid.Name = "petsGrid";
            this.petsGrid.RowHeadersWidth = 51;
            this.petsGrid.Size = new System.Drawing.Size(540, 480);
            this.petsGrid.TabIndex = 1;
            this.petsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.petsGrid_CellClick);
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(570, 55);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(45, 16);
            this.nameLabel.TabIndex = 2;
            this.nameLabel.Text = "Name";
            // 
            // nameField
            // 
            this.nameField.BorderRadius = 6;
            this.nameField.Location = new System.Drawing.Point(660, 48);
            this.nameField.Name = "nameField";
            this.nameField.Size = new System.Drawing.Size(220, 36);
            this.nameField.TabIndex = 3;
            // 
            // petTypeLabel
            // 
            this.petTypeLabel.AutoSize = true;
            this.petTypeLabel.Location = new System.Drawing.Point(570, 105);
            this.petTypeLabel.Name = "petTypeLabel";
            this.petTypeLabel.Size = new System.Drawing.Size(59, 16);
            this.petTypeLabel.TabIndex = 4;
            this.petTypeLabel.Text = "Pet Type";
            // 
            // petTypeField
            // 
            this.petTypeField.BorderRadius = 6;
            this.petTypeField.Location = new System.Drawing.Point(660, 98);
            this.petTypeField.Name = "petTypeField";
            this.petTypeField.Size = new System.Drawing.Size(220, 36);
            this.petTypeField.TabIndex = 5;
            // 
            // breedLabel
            // 
            this.breedLabel.AutoSize = true;
            this.breedLabel.Location = new System.Drawing.Point(570, 155);
            this.breedLabel.Name = "breedLabel";
            this.breedLabel.Size = new System.Drawing.Size(42, 16);
            this.breedLabel.TabIndex = 6;
            this.breedLabel.Text = "Breed";
            // 
            // breedField
            // 
            this.breedField.BorderRadius = 6;
            this.breedField.Location = new System.Drawing.Point(660, 148);
            this.breedField.Name = "breedField";
            this.breedField.Size = new System.Drawing.Size(220, 36);
            this.breedField.TabIndex = 7;
            // 
            // ageLabel
            // 
            this.ageLabel.AutoSize = true;
            this.ageLabel.Location = new System.Drawing.Point(570, 205);
            this.ageLabel.Name = "ageLabel";
            this.ageLabel.Size = new System.Drawing.Size(32, 16);
            this.ageLabel.TabIndex = 8;
            this.ageLabel.Text = "Age";
            // 
            // ageField
            // 
            this.ageField.BorderRadius = 6;
            this.ageField.Location = new System.Drawing.Point(660, 198);
            this.ageField.Name = "ageField";
            this.ageField.Size = new System.Drawing.Size(220, 36);
            this.ageField.TabIndex = 9;
            // 
            // genderLabel
            // 
            this.genderLabel.AutoSize = true;
            this.genderLabel.Location = new System.Drawing.Point(570, 255);
            this.genderLabel.Name = "genderLabel";
            this.genderLabel.Size = new System.Drawing.Size(53, 16);
            this.genderLabel.TabIndex = 10;
            this.genderLabel.Text = "Gender";
            // 
            // genderCombo
            // 
            this.genderCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.genderCombo.FormattingEnabled = true;
            this.genderCombo.Location = new System.Drawing.Point(660, 252);
            this.genderCombo.Name = "genderCombo";
            this.genderCombo.Size = new System.Drawing.Size(220, 24);
            this.genderCombo.TabIndex = 11;
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(573, 310);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(90, 40);
            this.addButton.TabIndex = 12;
            this.addButton.Text = "Add";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.Location = new System.Drawing.Point(680, 310);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(90, 40);
            this.updateButton.TabIndex = 13;
            this.updateButton.Text = "Update";
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(790, 310);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(90, 40);
            this.clearButton.TabIndex = 14;
            this.clearButton.Text = "Clear";
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // backButton
            // 
            this.backButton.Location = new System.Drawing.Point(12, 545);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(120, 40);
            this.backButton.TabIndex = 15;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // MyPetsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.genderCombo);
            this.Controls.Add(this.genderLabel);
            this.Controls.Add(this.ageField);
            this.Controls.Add(this.ageLabel);
            this.Controls.Add(this.breedField);
            this.Controls.Add(this.breedLabel);
            this.Controls.Add(this.petTypeField);
            this.Controls.Add(this.petTypeLabel);
            this.Controls.Add(this.nameField);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.petsGrid);
            this.Controls.Add(this.titleLabel);
            this.Name = "MyPetsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Pets";
            this.Load += new System.EventHandler(this.MyPetsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.petsGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.DataGridView petsGrid;
        private System.Windows.Forms.Label nameLabel;
        private Guna.UI2.WinForms.Guna2TextBox nameField;
        private System.Windows.Forms.Label petTypeLabel;
        private Guna.UI2.WinForms.Guna2TextBox petTypeField;
        private System.Windows.Forms.Label breedLabel;
        private Guna.UI2.WinForms.Guna2TextBox breedField;
        private System.Windows.Forms.Label ageLabel;
        private Guna.UI2.WinForms.Guna2TextBox ageField;
        private System.Windows.Forms.Label genderLabel;
        private System.Windows.Forms.ComboBox genderCombo;
        private Guna.UI2.WinForms.Guna2GradientButton addButton;
        private Guna.UI2.WinForms.Guna2GradientButton updateButton;
        private Guna.UI2.WinForms.Guna2GradientButton clearButton;
        private Guna.UI2.WinForms.Guna2GradientButton backButton;
    }
}