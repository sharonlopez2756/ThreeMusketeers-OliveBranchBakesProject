namespace OliveBranchBakesGroupProject.Branches.JoaoBirmingham
{
    partial class CustomerOrderForm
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
            this.btnSignIn = new System.Windows.Forms.Button();
            this.pnlAccentLine = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.lblInfoHeader = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPickup = new System.Windows.Forms.Label();
            this.dtpPickup = new System.Windows.Forms.DateTimePicker();
            this.pnlAllergy = new System.Windows.Forms.Panel();
            this.lblAllergyHeader = new System.Windows.Forms.Label();
            this.lblAllergyQuestion = new System.Windows.Forms.Label();
            this.rbNoAllergy = new System.Windows.Forms.RadioButton();
            this.rbHasAllergy = new System.Windows.Forms.RadioButton();
            this.txtAllergyDetails = new System.Windows.Forms.TextBox();
            this.lblMenuHeader = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.flpItems = new System.Windows.Forms.FlowLayoutPanel();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.lblMenuHint = new System.Windows.Forms.Label();
            this.lblOrderHeader = new System.Windows.Forms.Label();
            this.lvOrder = new System.Windows.Forms.ListView();
            this.colItem = new System.Windows.Forms.ColumnHeader();
            this.colQty = new System.Windows.Forms.ColumnHeader();
            this.colPrice = new System.Windows.Forms.ColumnHeader();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnChangeQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblPickupNote = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblPrototypeNote = new System.Windows.Forms.Label();
            this.btnReviewOrder = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.pnlAllergy.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlOrder.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.pnlHeader.Controls.Add(this.btnSignIn);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 64);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Place Your Order";
            // 
            // btnSignIn
            // 
            this.btnSignIn.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(217, 162, 58);
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnSignIn.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnSignIn.Location = new System.Drawing.Point(950, 8);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(230, 48);
            this.btnSignIn.TabIndex = 0;
            this.btnSignIn.Text = "Sign In to My Account";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // pnlAccentLine
            // 
            this.pnlAccentLine.BackColor = System.Drawing.Color.FromArgb(196, 98, 45);
            this.pnlAccentLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccentLine.Location = new System.Drawing.Point(0, 64);
            this.pnlAccentLine.Name = "pnlAccentLine";
            this.pnlAccentLine.Size = new System.Drawing.Size(1200, 4);
            this.pnlAccentLine.TabIndex = 3;
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.tlpMain.ColumnCount = 3;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpMain.Controls.Add(this.pnlInfo, 0, 0);
            this.tlpMain.Controls.Add(this.pnlMenu, 1, 0);
            this.tlpMain.Controls.Add(this.pnlOrder, 2, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 68);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(10);
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1200, 596);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlInfo
            // 
            this.pnlInfo.AutoScroll = true;
            this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.pnlInfo.Controls.Add(this.pnlAllergy);
            this.pnlInfo.Controls.Add(this.dtpPickup);
            this.pnlInfo.Controls.Add(this.lblPickup);
            this.pnlInfo.Controls.Add(this.txtEmail);
            this.pnlInfo.Controls.Add(this.lblEmail);
            this.pnlInfo.Controls.Add(this.txtPhone);
            this.pnlInfo.Controls.Add(this.lblPhone);
            this.pnlInfo.Controls.Add(this.txtName);
            this.pnlInfo.Controls.Add(this.lblName);
            this.pnlInfo.Controls.Add(this.lblInfoHeader);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfo.Margin = new System.Windows.Forms.Padding(8);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.TabIndex = 0;
            // 
            // lblInfoHeader
            // 
            this.lblInfoHeader.AutoSize = true;
            this.lblInfoHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblInfoHeader.ForeColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lblInfoHeader.Location = new System.Drawing.Point(15, 12);
            this.lblInfoHeader.Name = "lblInfoHeader";
            this.lblInfoHeader.TabIndex = 10;
            this.lblInfoHeader.Text = "1. Your Information";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblName.Location = new System.Drawing.Point(15, 50);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 11;
            this.lblName.Text = "Full Name";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.txtName.Location = new System.Drawing.Point(15, 74);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(330, 34);
            this.txtName.TabIndex = 0;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblPhone.Location = new System.Drawing.Point(15, 114);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 12;
            this.lblPhone.Text = "Phone Number (10 digits)";
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.txtPhone.Location = new System.Drawing.Point(15, 138);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(330, 34);
            this.txtPhone.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblEmail.Location = new System.Drawing.Point(15, 178);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 13;
            this.lblEmail.Text = "Email (optional for guests)";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.txtEmail.Location = new System.Drawing.Point(15, 202);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(330, 34);
            this.txtEmail.TabIndex = 2;
            // 
            // lblPickup
            // 
            this.lblPickup.AutoSize = true;
            this.lblPickup.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblPickup.Location = new System.Drawing.Point(15, 242);
            this.lblPickup.Name = "lblPickup";
            this.lblPickup.TabIndex = 14;
            this.lblPickup.Text = "Pickup Date (pickup only)";
            // 
            // dtpPickup
            // 
            this.dtpPickup.CalendarForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.dtpPickup.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpPickup.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpPickup.Location = new System.Drawing.Point(15, 266);
            this.dtpPickup.Name = "dtpPickup";
            this.dtpPickup.Size = new System.Drawing.Size(330, 34);
            this.dtpPickup.TabIndex = 3;
            this.dtpPickup.ValueChanged += new System.EventHandler(this.dtpPickup_ValueChanged);
            // 
            // pnlAllergy
            // 
            this.pnlAllergy.BackColor = System.Drawing.Color.FromArgb(252, 239, 208);
            this.pnlAllergy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAllergy.Controls.Add(this.txtAllergyDetails);
            this.pnlAllergy.Controls.Add(this.rbHasAllergy);
            this.pnlAllergy.Controls.Add(this.rbNoAllergy);
            this.pnlAllergy.Controls.Add(this.lblAllergyQuestion);
            this.pnlAllergy.Controls.Add(this.lblAllergyHeader);
            this.pnlAllergy.Location = new System.Drawing.Point(15, 310);
            this.pnlAllergy.Name = "pnlAllergy";
            this.pnlAllergy.Size = new System.Drawing.Size(335, 245);
            this.pnlAllergy.TabIndex = 4;
            // 
            // lblAllergyHeader
            // 
            this.lblAllergyHeader.AutoSize = true;
            this.lblAllergyHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAllergyHeader.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblAllergyHeader.Location = new System.Drawing.Point(10, 8);
            this.lblAllergyHeader.Name = "lblAllergyHeader";
            this.lblAllergyHeader.TabIndex = 10;
            this.lblAllergyHeader.Text = "2. Allergy Information (required)";
            // 
            // lblAllergyQuestion
            // 
            this.lblAllergyQuestion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAllergyQuestion.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblAllergyQuestion.Location = new System.Drawing.Point(10, 38);
            this.lblAllergyQuestion.Name = "lblAllergyQuestion";
            this.lblAllergyQuestion.Size = new System.Drawing.Size(310, 46);
            this.lblAllergyQuestion.TabIndex = 11;
            this.lblAllergyQuestion.Text = "Does anyone who will eat this order have a food allergy?";
            // 
            // rbNoAllergy
            // 
            this.rbNoAllergy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbNoAllergy.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.rbNoAllergy.Location = new System.Drawing.Point(12, 86);
            this.rbNoAllergy.Name = "rbNoAllergy";
            this.rbNoAllergy.Size = new System.Drawing.Size(300, 36);
            this.rbNoAllergy.TabIndex = 0;
            this.rbNoAllergy.TabStop = true;
            this.rbNoAllergy.Text = "No allergies";
            this.rbNoAllergy.UseVisualStyleBackColor = true;
            // 
            // rbHasAllergy
            // 
            this.rbHasAllergy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbHasAllergy.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.rbHasAllergy.Location = new System.Drawing.Point(12, 124);
            this.rbHasAllergy.Name = "rbHasAllergy";
            this.rbHasAllergy.Size = new System.Drawing.Size(300, 36);
            this.rbHasAllergy.TabIndex = 1;
            this.rbHasAllergy.TabStop = true;
            this.rbHasAllergy.Text = "Yes - describe (ex: nut allergy)";
            this.rbHasAllergy.UseVisualStyleBackColor = true;
            // 
            // txtAllergyDetails
            // 
            this.txtAllergyDetails.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.txtAllergyDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAllergyDetails.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtAllergyDetails.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.txtAllergyDetails.Location = new System.Drawing.Point(12, 164);
            this.txtAllergyDetails.Multiline = true;
            this.txtAllergyDetails.Name = "txtAllergyDetails";
            this.txtAllergyDetails.Size = new System.Drawing.Size(308, 66);
            this.txtAllergyDetails.TabIndex = 2;
            // 
            // pnlMenu
            // 
            this.pnlMenu.AutoScroll = true;
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.pnlMenu.Controls.Add(this.lblMenuHint);
            this.pnlMenu.Controls.Add(this.btnAddItem);
            this.pnlMenu.Controls.Add(this.nudQty);
            this.pnlMenu.Controls.Add(this.lblQty);
            this.pnlMenu.Controls.Add(this.flpItems);
            this.pnlMenu.Controls.Add(this.cboCategory);
            this.pnlMenu.Controls.Add(this.lblCategory);
            this.pnlMenu.Controls.Add(this.lblMenuHeader);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenu.Margin = new System.Windows.Forms.Padding(8);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.TabIndex = 1;
            // 
            // lblMenuHeader
            // 
            this.lblMenuHeader.AutoSize = true;
            this.lblMenuHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblMenuHeader.ForeColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lblMenuHeader.Location = new System.Drawing.Point(15, 12);
            this.lblMenuHeader.Name = "lblMenuHeader";
            this.lblMenuHeader.TabIndex = 10;
            this.lblMenuHeader.Text = "3. Choose From Our Menu";
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblCategory.Location = new System.Drawing.Point(15, 54);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 13;
            this.lblCategory.Text = "Category";
            //
            // cboCategory
            //
            this.cboCategory.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cboCategory.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.cboCategory.Location = new System.Drawing.Point(110, 50);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(303, 29);
            this.cboCategory.TabIndex = 0;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            //
            // flpItems
            //
            this.flpItems.AutoScroll = true;
            this.flpItems.Location = new System.Drawing.Point(15, 95);
            this.flpItems.Name = "flpItems";
            this.flpItems.Size = new System.Drawing.Size(410, 290);
            this.flpItems.TabIndex = 1;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblQty.Location = new System.Drawing.Point(15, 400);
            this.lblQty.Name = "lblQty";
            this.lblQty.TabIndex = 11;
            this.lblQty.Text = "How many?";
            // 
            // nudQty
            // 
            this.nudQty.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.nudQty.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.nudQty.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.nudQty.Location = new System.Drawing.Point(15, 426);
            this.nudQty.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(100, 39);
            this.nudQty.TabIndex = 2;
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.btnAddItem.Location = new System.Drawing.Point(130, 420);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(283, 52);
            this.btnAddItem.TabIndex = 3;
            this.btnAddItem.Text = "Add to Order";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // lblMenuHint
            // 
            this.lblMenuHint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblMenuHint.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblMenuHint.Location = new System.Drawing.Point(15, 485);
            this.lblMenuHint.Name = "lblMenuHint";
            this.lblMenuHint.Size = new System.Drawing.Size(398, 60);
            this.lblMenuHint.TabIndex = 12;
            this.lblMenuHint.Text = "Tap an item, choose how many, then tap Add to Order.";
            // 
            // pnlOrder
            // 
            this.pnlOrder.AutoScroll = true;
            this.pnlOrder.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.pnlOrder.Controls.Add(this.lblPickupNote);
            this.pnlOrder.Controls.Add(this.btnRemoveItem);
            this.pnlOrder.Controls.Add(this.btnChangeQty);
            this.pnlOrder.Controls.Add(this.lblTotal);
            this.pnlOrder.Controls.Add(this.lvOrder);
            this.pnlOrder.Controls.Add(this.lblOrderHeader);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrder.Margin = new System.Windows.Forms.Padding(8);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.TabIndex = 2;
            // 
            // lblOrderHeader
            // 
            this.lblOrderHeader.AutoSize = true;
            this.lblOrderHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblOrderHeader.ForeColor = System.Drawing.Color.FromArgb(91, 107, 47);
            this.lblOrderHeader.Location = new System.Drawing.Point(15, 12);
            this.lblOrderHeader.Name = "lblOrderHeader";
            this.lblOrderHeader.TabIndex = 10;
            this.lblOrderHeader.Text = "4. Your Order";
            // 
            // colItem
            // 
            this.colItem.Text = "Item";
            this.colItem.Width = 165;
            // 
            // colQty
            // 
            this.colQty.Text = "Qty";
            this.colQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colQty.Width = 50;
            // 
            // colPrice
            // 
            this.colPrice.Text = "Price";
            this.colPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colPrice.Width = 85;
            // 
            // lvOrder
            // 
            this.lvOrder.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.lvOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvOrder.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colItem, this.colQty, this.colPrice });
            this.lvOrder.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lvOrder.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lvOrder.FullRowSelect = true;
            this.lvOrder.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvOrder.Location = new System.Drawing.Point(15, 50);
            this.lvOrder.MultiSelect = false;
            this.lvOrder.Name = "lvOrder";
            this.lvOrder.Size = new System.Drawing.Size(308, 250);
            this.lvOrder.TabIndex = 0;
            this.lvOrder.View = System.Windows.Forms.View.Details;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblTotal.Location = new System.Drawing.Point(15, 312);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 11;
            this.lblTotal.Text = "Subtotal: $0.00";
            //
            // btnChangeQty
            //
            this.btnChangeQty.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.btnChangeQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnChangeQty.FlatAppearance.BorderSize = 2;
            this.btnChangeQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeQty.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnChangeQty.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnChangeQty.Location = new System.Drawing.Point(15, 355);
            this.btnChangeQty.Name = "btnChangeQty";
            this.btnChangeQty.Size = new System.Drawing.Size(308, 50);
            this.btnChangeQty.TabIndex = 1;
            this.btnChangeQty.Text = "Change Quantity";
            this.btnChangeQty.UseVisualStyleBackColor = false;
            this.btnChangeQty.Click += new System.EventHandler(this.btnChangeQty_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnRemoveItem.FlatAppearance.BorderSize = 2;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnRemoveItem.Location = new System.Drawing.Point(15, 415);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(308, 50);
            this.btnRemoveItem.TabIndex = 2;
            this.btnRemoveItem.Text = "Remove Selected Item";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // lblPickupNote
            // 
            this.lblPickupNote.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPickupNote.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblPickupNote.Location = new System.Drawing.Point(15, 480);
            this.lblPickupNote.Name = "lblPickupNote";
            this.lblPickupNote.Size = new System.Drawing.Size(308, 65);
            this.lblPickupNote.TabIndex = 12;
            this.lblPickupNote.Text = "All orders are pickup only. You will check your order on the next screen before it is sent.";
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(243, 234, 217);
            this.pnlFooter.Controls.Add(this.btnReviewOrder);
            this.pnlFooter.Controls.Add(this.lblPrototypeNote);
            this.pnlFooter.Controls.Add(this.btnBack);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 664);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1200, 76);
            this.pnlFooter.TabIndex = 1;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(255, 252, 245);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnBack.FlatAppearance.BorderSize = 2;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnBack.Location = new System.Drawing.Point(20, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(160, 52);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblPrototypeNote
            // 
            this.lblPrototypeNote.AutoSize = true;
            this.lblPrototypeNote.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Italic);
            this.lblPrototypeNote.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.lblPrototypeNote.Location = new System.Drawing.Point(200, 26);
            this.lblPrototypeNote.Name = "lblPrototypeNote";
            this.lblPrototypeNote.TabIndex = 2;
            this.lblPrototypeNote.Text = "Check your order, then tap Review Order to see your total.";
            // 
            // btnReviewOrder
            // 
            this.btnReviewOrder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnReviewOrder.BackColor = System.Drawing.Color.FromArgb(217, 162, 58);
            this.btnReviewOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviewOrder.FlatAppearance.BorderSize = 0;
            this.btnReviewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviewOrder.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnReviewOrder.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.btnReviewOrder.Location = new System.Drawing.Point(960, 12);
            this.btnReviewOrder.Name = "btnReviewOrder";
            this.btnReviewOrder.Size = new System.Drawing.Size(220, 52);
            this.btnReviewOrder.TabIndex = 0;
            this.btnReviewOrder.Text = "Review Order";
            this.btnReviewOrder.UseVisualStyleBackColor = false;
            this.btnReviewOrder.Click += new System.EventHandler(this.btnReviewOrder_Click);
            // 
            // CustomerOrderForm
            // 
            this.AcceptButton = this.btnReviewOrder;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(251, 246, 236);
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pnlAccentLine);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ForeColor = System.Drawing.Color.FromArgb(74, 46, 26);
            this.MinimumSize = new System.Drawing.Size(1024, 700);
            this.Name = "CustomerOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Birmingham - Place Your Order";
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlAllergy.ResumeLayout(false);
            this.pnlAllergy.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Panel pnlAccentLine;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Label lblInfoHeader;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPickup;
        private System.Windows.Forms.DateTimePicker dtpPickup;
        private System.Windows.Forms.Panel pnlAllergy;
        private System.Windows.Forms.Label lblAllergyHeader;
        private System.Windows.Forms.Label lblAllergyQuestion;
        private System.Windows.Forms.RadioButton rbNoAllergy;
        private System.Windows.Forms.RadioButton rbHasAllergy;
        private System.Windows.Forms.TextBox txtAllergyDetails;
        private System.Windows.Forms.Label lblMenuHeader;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.FlowLayoutPanel flpItems;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Label lblMenuHint;
        private System.Windows.Forms.Label lblOrderHeader;
        private System.Windows.Forms.ListView lvOrder;
        private System.Windows.Forms.ColumnHeader colItem;
        private System.Windows.Forms.ColumnHeader colQty;
        private System.Windows.Forms.ColumnHeader colPrice;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnChangeQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblPickupNote;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblPrototypeNote;
        private System.Windows.Forms.Button btnReviewOrder;
    }
}
