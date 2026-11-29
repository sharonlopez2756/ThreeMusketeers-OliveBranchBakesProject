namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    partial class WelcomeForm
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
            this.pnlTopStrip = new System.Windows.Forms.Panel();
            this.pnlSeasonalStrip = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.btnStartOrder = new System.Windows.Forms.Button();
            this.btnAccount = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.lnkAbout = new System.Windows.Forms.LinkLabel();
            this.btnBackToConsole = new System.Windows.Forms.Button();
            this.lnkMenuData = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopStrip
            // 
            this.pnlTopStrip.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.pnlTopStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopStrip.Location = new System.Drawing.Point(0, 0);
            this.pnlTopStrip.Name = "pnlTopStrip";
            this.pnlTopStrip.Size = new System.Drawing.Size(1000, 12);
            this.pnlTopStrip.TabIndex = 10;
            // 
            // pnlSeasonalStrip
            // 
            this.pnlSeasonalStrip.BackColor = System.Drawing.Color.FromArgb(196, 98, 45);
            this.pnlSeasonalStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSeasonalStrip.Location = new System.Drawing.Point(0, 674);
            this.pnlSeasonalStrip.Name = "pnlSeasonalStrip";
            this.pnlSeasonalStrip.Size = new System.Drawing.Size(1000, 6);
            this.pnlSeasonalStrip.TabIndex = 11;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::OliveBranchBakesGroupProject.Properties.Resources.joaomontgomerylogo;
            this.picLogo.Location = new System.Drawing.Point(410, 35);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 180);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 12;
            this.picLogo.TabStop = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblWelcome.Location = new System.Drawing.Point(50, 225);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(900, 55);
            this.lblWelcome.TabIndex = 13;
            this.lblWelcome.Text = "Welcome to Olive Branch Bakes Montgomery";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTagline
            // 
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblTagline.Location = new System.Drawing.Point(50, 282);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(900, 35);
            this.lblTagline.TabIndex = 14;
            this.lblTagline.Text = "Baked with love. What would you like to do today?";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStartOrder
            // 
            this.btnStartOrder.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.btnStartOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartOrder.FlatAppearance.BorderSize = 0;
            this.btnStartOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartOrder.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.btnStartOrder.ForeColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.btnStartOrder.Location = new System.Drawing.Point(300, 345);
            this.btnStartOrder.Name = "btnStartOrder";
            this.btnStartOrder.Size = new System.Drawing.Size(400, 70);
            this.btnStartOrder.TabIndex = 0;
            this.btnStartOrder.Text = "Start an Order";
            this.btnStartOrder.UseVisualStyleBackColor = false;
            this.btnStartOrder.Click += new System.EventHandler(this.btnStartOrder_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.FromArgb(217, 162, 58);
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnAccount.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnAccount.Location = new System.Drawing.Point(300, 430);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(400, 70);
            this.btnAccount.TabIndex = 1;
            this.btnAccount.Text = "Sign In / Create Account";
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // btnAdmin
            // 
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnAdmin.FlatAppearance.BorderSize = 2;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAdmin.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnAdmin.Location = new System.Drawing.Point(375, 550);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(250, 52);
            this.btnAdmin.TabIndex = 2;
            this.btnAdmin.Text = "Staff Login";
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // 
            // lnkAbout
            // 
            this.lnkAbout.ActiveLinkColor = System.Drawing.Color.FromArgb(196, 98, 45);
            this.lnkAbout.AutoSize = true;
            this.lnkAbout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lnkAbout.LinkColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lnkAbout.Location = new System.Drawing.Point(820, 635);
            this.lnkAbout.Name = "lnkAbout";
            this.lnkAbout.Size = new System.Drawing.Size(140, 25);
            this.lnkAbout.TabIndex = 3;
            this.lnkAbout.TabStop = true;
            this.lnkAbout.Text = "About this project";
            this.lnkAbout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkAbout_LinkClicked);
            //
            // lnkMenuData
            //
            this.lnkMenuData.ActiveLinkColor = System.Drawing.Color.FromArgb(196, 98, 45);
            this.lnkMenuData.AutoSize = true;
            this.lnkMenuData.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lnkMenuData.LinkColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lnkMenuData.Location = new System.Drawing.Point(700, 635);
            this.lnkMenuData.Name = "lnkMenuData";
            this.lnkMenuData.Size = new System.Drawing.Size(90, 25);
            this.lnkMenuData.TabIndex = 4;
            this.lnkMenuData.TabStop = true;
            this.lnkMenuData.Text = "Menu Data";
            this.lnkMenuData.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMenuData_LinkClicked);
            // 
            // btnBackToConsole
            // 
            this.btnBackToConsole.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.btnBackToConsole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToConsole.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnBackToConsole.FlatAppearance.BorderSize = 2;
            this.btnBackToConsole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToConsole.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnBackToConsole.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnBackToConsole.Location = new System.Drawing.Point(40, 605);
            this.btnBackToConsole.Name = "btnBackToConsole";
            this.btnBackToConsole.Size = new System.Drawing.Size(190, 52);
            this.btnBackToConsole.TabIndex = 5;
            this.btnBackToConsole.Text = "Back to Console";
            this.btnBackToConsole.UseVisualStyleBackColor = false;
            this.btnBackToConsole.Click += new System.EventHandler(this.btnBackToConsole_Click);
            // 
            // WelcomeForm
            // 
            this.AcceptButton = this.btnStartOrder;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.lnkMenuData);
            this.Controls.Add(this.btnBackToConsole);
            this.Controls.Add(this.lnkAbout);
            this.Controls.Add(this.btnAdmin);
            this.Controls.Add(this.btnAccount);
            this.Controls.Add(this.btnStartOrder);
            this.Controls.Add(this.lblTagline);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.pnlSeasonalStrip);
            this.Controls.Add(this.pnlTopStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "WelcomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Montgomery";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.WelcomeForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopStrip;
        private System.Windows.Forms.Panel pnlSeasonalStrip;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Button btnStartOrder;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.LinkLabel lnkAbout;
        private System.Windows.Forms.Button btnBackToConsole;
        private System.Windows.Forms.LinkLabel lnkMenuData;
    }
}
