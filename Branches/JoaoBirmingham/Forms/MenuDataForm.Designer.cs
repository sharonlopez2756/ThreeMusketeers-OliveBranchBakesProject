namespace OliveBranchBakesGroupProject.Branches.JoaoBirmingham
{
    partial class MenuDataForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colSeasonal = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblPath = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Menu Data";
            //
            // dgvMenu
            //
            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.AutoGenerateColumns = false;
            this.dgvMenu.BackgroundColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.dgvMenu.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.dgvMenu.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMenu.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.dgvMenu.ColumnHeadersHeight = 40;
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMenu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colName, this.colPrice, this.colAvailable, this.colSeasonal });
            this.dgvMenu.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.dgvMenu.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.dgvMenu.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 239, 208);
            this.dgvMenu.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.dgvMenu.EnableHeadersVisualStyles = false;
            this.dgvMenu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dgvMenu.Location = new System.Drawing.Point(20, 65);
            this.dgvMenu.MultiSelect = false;
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.RowHeadersVisible = false;
            this.dgvMenu.RowTemplate.Height = 36;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(840, 300);
            this.dgvMenu.TabIndex = 0;
            this.dgvMenu.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvMenu_DataError);
            //
            // colName
            //
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 320;
            //
            // colPrice
            //
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.DefaultCellStyle.Format = "0.00";
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.Width = 150;
            //
            // colAvailable
            //
            this.colAvailable.DataPropertyName = "IsAvailable";
            this.colAvailable.HeaderText = "Available";
            this.colAvailable.Name = "colAvailable";
            this.colAvailable.Width = 150;
            //
            // colSeasonal
            //
            this.colSeasonal.DataPropertyName = "IsSeasonal";
            this.colSeasonal.HeaderText = "Seasonal";
            this.colSeasonal.Name = "colSeasonal";
            this.colSeasonal.ReadOnly = true;
            this.colSeasonal.Width = 150;
            //
            // lblPath
            //
            this.lblPath.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPath.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblPath.Location = new System.Drawing.Point(20, 380);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(840, 55);
            this.lblPath.Text = "";
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 450);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 50);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // MenuDataForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.ClientSize = new System.Drawing.Size(880, 520);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MenuDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Birmingham - Menu Data";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAvailable;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSeasonal;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Button btnSave;
    }
}
