namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    partial class OrderSummaryForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlAccentLine = new System.Windows.Forms.Panel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblPickup = new System.Windows.Forms.Label();
            this.lvItems = new System.Windows.Forms.ListView();
            this.colItem = new System.Windows.Forms.ColumnHeader();
            this.colQty = new System.Windows.Forms.ColumnHeader();
            this.colPrice = new System.Windows.Forms.ColumnHeader();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAllergy = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnPlace = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(620, 64);
            this.pnlHeader.TabIndex = 0;
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Order Summary";
            //
            // pnlAccentLine
            //
            this.pnlAccentLine.BackColor = System.Drawing.Color.FromArgb(196, 98, 45);
            this.pnlAccentLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccentLine.Location = new System.Drawing.Point(0, 64);
            this.pnlAccentLine.Name = "pnlAccentLine";
            this.pnlAccentLine.Size = new System.Drawing.Size(620, 4);
            this.pnlAccentLine.TabIndex = 1;
            //
            // lblCustomer
            //
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.Location = new System.Drawing.Point(30, 85);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(560, 28);
            this.lblCustomer.Text = "";
            //
            // lblPickup
            //
            this.lblPickup.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPickup.Location = new System.Drawing.Point(30, 115);
            this.lblPickup.Name = "lblPickup";
            this.lblPickup.Size = new System.Drawing.Size(560, 28);
            this.lblPickup.Text = "";
            //
            // lvItems
            //
            this.lvItems.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.lvItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colItem, this.colQty, this.colPrice });
            this.lvItems.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lvItems.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lvItems.FullRowSelect = true;
            this.lvItems.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvItems.Location = new System.Drawing.Point(30, 152);
            this.lvItems.MultiSelect = false;
            this.lvItems.Name = "lvItems";
            this.lvItems.Size = new System.Drawing.Size(560, 200);
            this.lvItems.TabIndex = 0;
            this.lvItems.View = System.Windows.Forms.View.Details;
            //
            // colItem
            //
            this.colItem.Text = "Item";
            this.colItem.Width = 330;
            //
            // colQty
            //
            this.colQty.Text = "Qty";
            this.colQty.Width = 70;
            //
            // colPrice
            //
            this.colPrice.Text = "Price";
            this.colPrice.Width = 130;
            //
            // lblSubtotal
            //
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblSubtotal.Location = new System.Drawing.Point(30, 365);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(560, 28);
            this.lblSubtotal.Text = "";
            //
            // lblDiscount
            //
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblDiscount.Location = new System.Drawing.Point(30, 393);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(560, 28);
            this.lblDiscount.Text = "";
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(30, 421);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(560, 34);
            this.lblTotal.Text = "";
            //
            // lblAllergy
            //
            this.lblAllergy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblAllergy.Location = new System.Drawing.Point(30, 465);
            this.lblAllergy.Name = "lblAllergy";
            this.lblAllergy.Size = new System.Drawing.Size(560, 56);
            this.lblAllergy.Text = "";
            //
            // lblNote
            //
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblNote.Location = new System.Drawing.Point(30, 525);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(560, 40);
            this.lblNote.Text = "Totals are only for Olivia to read. There is no online payment, you pay when you pick up.";
            //
            // btnBack
            //
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnBack.Location = new System.Drawing.Point(30, 580);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(260, 50);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back to Order";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            //
            // btnPlace
            //
            this.btnPlace.BackColor = System.Drawing.Color.FromArgb(217, 162, 58);
            this.btnPlace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlace.FlatAppearance.BorderSize = 0;
            this.btnPlace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlace.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPlace.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnPlace.Location = new System.Drawing.Point(330, 580);
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.Size = new System.Drawing.Size(260, 50);
            this.btnPlace.TabIndex = 2;
            this.btnPlace.Text = "Place Order";
            this.btnPlace.UseVisualStyleBackColor = false;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            //
            // OrderSummaryForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(620, 660);
            this.Controls.Add(this.btnPlace);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblAllergy);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblDiscount);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lvItems);
            this.Controls.Add(this.lblPickup);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.pnlAccentLine);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderSummaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Montgomery - Order Summary";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlAccentLine;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblPickup;
        private System.Windows.Forms.ListView lvItems;
        private System.Windows.Forms.ColumnHeader colItem;
        private System.Windows.Forms.ColumnHeader colQty;
        private System.Windows.Forms.ColumnHeader colPrice;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblAllergy;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnPlace;
    }
}
