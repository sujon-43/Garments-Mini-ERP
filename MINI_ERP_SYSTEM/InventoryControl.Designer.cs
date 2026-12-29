namespace MINI_ERP_SYSTEM
{
    partial class InventoryControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            label1 = new Label();
            btnAdditem = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblOFStock = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblLowStock = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblTotal = new Label();
            label4 = new Label();
            pnlForm = new Panel();
            txtReorderLevel = new TextBox();
            cmbUnit = new ComboBox();
            cmbCategory = new ComboBox();
            cmbItemName = new ComboBox();
            label11 = new Label();
            txtQuantity = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtItemCode = new TextBox();
            label10 = new Label();
            dgvInventory = new DataGridView();
            colItemCode = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colQuantityInStock = new DataGridViewTextBoxColumn();
            colItemId = new DataGridViewTextBoxColumn();
            colReorderLevel = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnAdditem);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1257, 119);
            pnlHeader.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(27, 72);
            label1.Name = "label1";
            label1.Size = new Size(213, 20);
            label1.TabIndex = 5;
            label1.Text = "keep stock levels under control";
            // 
            // btnAdditem
            // 
            btnAdditem.BackColor = Color.FromArgb(23, 98, 78);
            btnAdditem.Cursor = Cursors.Hand;
            btnAdditem.FlatAppearance.BorderSize = 0;
            btnAdditem.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnAdditem.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnAdditem.FlatStyle = FlatStyle.Flat;
            btnAdditem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdditem.ForeColor = Color.White;
            btnAdditem.Location = new Point(1022, 39);
            btnAdditem.Margin = new Padding(3, 4, 3, 4);
            btnAdditem.Name = "btnAdditem";
            btnAdditem.Size = new Size(200, 53);
            btnAdditem.TabIndex = 4;
            btnAdditem.Text = "Add Item";
            btnAdditem.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(21, 84);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(0, 20);
            lblEmployeeSubtitle.TabIndex = 2;
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(21, 19);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(191, 50);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Inventory";
            lblEmployeeTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(pnlCard3, 2, 0);
            tableLayoutPanel1.Controls.Add(pnlCard2, 1, 0);
            tableLayoutPanel1.Controls.Add(pnlCard1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 119);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 204F));
            tableLayoutPanel1.Size = new Size(1257, 204);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblOFStock);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(838, 11);
            pnlCard3.Margin = new Padding(0, 11, 9, 11);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(410, 182);
            pnlCard3.TabIndex = 9;
            // 
            // lblOFStock
            // 
            lblOFStock.AutoSize = true;
            lblOFStock.BackColor = Color.Transparent;
            lblOFStock.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOFStock.ForeColor = SystemColors.ButtonHighlight;
            lblOFStock.Location = new Point(160, 69);
            lblOFStock.Name = "lblOFStock";
            lblOFStock.Size = new Size(69, 54);
            lblOFStock.TabIndex = 12;
            lblOFStock.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(129, 29);
            label2.Name = "label2";
            label2.Size = new Size(155, 32);
            label2.TabIndex = 13;
            label2.Text = "Out of Stock";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblLowStock);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(419, 11);
            pnlCard2.Margin = new Padding(0, 11, 9, 11);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(410, 182);
            pnlCard2.TabIndex = 8;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.BackColor = Color.Transparent;
            lblLowStock.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = SystemColors.ButtonHighlight;
            lblLowStock.Location = new Point(182, 69);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(69, 54);
            lblLowStock.TabIndex = 10;
            lblLowStock.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(160, 29);
            label3.Name = "label3";
            label3.Size = new Size(128, 32);
            label3.TabIndex = 11;
            label3.Text = "Low Stock";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(lblTotal);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 11);
            pnlCard1.Margin = new Padding(0, 11, 9, 11);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(410, 182);
            pnlCard1.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.ButtonHighlight;
            lblTotal.Location = new Point(157, 69);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 54);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(144, 27);
            label4.Name = "label4";
            label4.Size = new Size(140, 32);
            label4.TabIndex = 9;
            label4.Text = "Total Items";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(txtReorderLevel);
            pnlForm.Controls.Add(cmbUnit);
            pnlForm.Controls.Add(cmbCategory);
            pnlForm.Controls.Add(cmbItemName);
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtQuantity);
            pnlForm.Controls.Add(label5);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtItemCode);
            pnlForm.Controls.Add(label10);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(800, 323);
            pnlForm.Margin = new Padding(3, 4, 3, 4);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(457, 610);
            pnlForm.TabIndex = 12;
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Location = new Point(24, 476);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(230, 27);
            txtReorderLevel.TabIndex = 37;
            // 
            // cmbUnit
            // 
            cmbUnit.BackColor = Color.FromArgb(36, 59, 64);
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FlatStyle = FlatStyle.Flat;
            cmbUnit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbUnit.ForeColor = Color.White;
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Items.AddRange(new object[] { "Meter", "Yard", "Kg", "Piece", "Dozen", "Roll", "Cone", "Box" });
            cmbUnit.Location = new Point(24, 299);
            cmbUnit.Margin = new Padding(3, 4, 3, 4);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(230, 29);
            cmbUnit.TabIndex = 36;
            // 
            // cmbCategory
            // 
            cmbCategory.BackColor = Color.FromArgb(36, 59, 64);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCategory.ForeColor = Color.White;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Cutting", "Finishing", "Sewing" });
            cmbCategory.Location = new Point(24, 237);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(230, 29);
            cmbCategory.TabIndex = 35;
            // 
            // cmbItemName
            // 
            cmbItemName.BackColor = Color.FromArgb(36, 59, 64);
            cmbItemName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItemName.FlatStyle = FlatStyle.Flat;
            cmbItemName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbItemName.ForeColor = Color.White;
            cmbItemName.FormattingEnabled = true;
            cmbItemName.Items.AddRange(new object[] { "Cotton Fabric", "", "Polyester Fabric", "", "Sewing Thread", "", "Buttons", "", "Zipper", "", "Rib ", "Fabric", " ", "Interlining", "", "Label", "", "Poly Bag", "", "Carton Box", "", "Elastic", "", "Needle" });
            cmbItemName.Location = new Point(24, 161);
            cmbItemName.Margin = new Padding(3, 4, 3, 4);
            cmbItemName.Name = "cmbItemName";
            cmbItemName.Size = new Size(230, 29);
            cmbItemName.TabIndex = 34;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(24, 4);
            label11.Name = "label11";
            label11.Size = new Size(178, 32);
            label11.TabIndex = 33;
            label11.Text = "Add New Item";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.FromArgb(36, 59, 64);
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.ForeColor = Color.White;
            txtQuantity.Location = new Point(24, 381);
            txtQuantity.Margin = new Padding(3, 4, 3, 4);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(363, 29);
            txtQuantity.TabIndex = 31;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(24, 125);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 26;
            label5.Text = "Item Name";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(52, 71, 70);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(198, 525);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 55);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(23, 98, 78);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(24, 525);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 55);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(24, 436);
            label9.Name = "label9";
            label9.Size = new Size(100, 20);
            label9.TabIndex = 22;
            label9.Text = "Reorder Level";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(22, 357);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 19;
            label7.Text = "Quantity ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(24, 275);
            label6.Name = "label6";
            label6.Size = new Size(36, 20);
            label6.TabIndex = 17;
            label6.Text = "Unit";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(24, 199);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 15;
            label8.Text = "Category";
            // 
            // txtItemCode
            // 
            txtItemCode.BackColor = Color.FromArgb(36, 59, 64);
            txtItemCode.BorderStyle = BorderStyle.FixedSingle;
            txtItemCode.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtItemCode.ForeColor = Color.FromArgb(230, 241, 239);
            txtItemCode.Location = new Point(24, 75);
            txtItemCode.Margin = new Padding(3, 4, 3, 4);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.Size = new Size(363, 29);
            txtItemCode.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(24, 51);
            label10.Name = "label10";
            label10.Size = new Size(60, 20);
            label10.TabIndex = 5;
            label10.Text = "Item no";
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvInventory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvInventory.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInventory.ColumnHeadersHeight = 45;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInventory.Columns.AddRange(new DataGridViewColumn[] { colItemCode, colItemName, colCategory, colUnit, colQuantityInStock, colItemId, colReorderLevel });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvInventory.DefaultCellStyle = dataGridViewCellStyle3;
            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.EnableHeadersVisualStyles = false;
            dgvInventory.GridColor = Color.FromArgb(41, 65, 59);
            dgvInventory.Location = new Point(0, 323);
            dgvInventory.Margin = new Padding(3, 4, 3, 4);
            dgvInventory.Name = "dgvInventory";
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.RowHeadersWidth = 51;
            dgvInventory.RowTemplate.Height = 40;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(800, 610);
            dgvInventory.TabIndex = 20;
            // 
            // colItemCode
            // 
            colItemCode.FillWeight = 80F;
            colItemCode.HeaderText = "Item Code";
            colItemCode.MinimumWidth = 6;
            colItemCode.Name = "colItemCode";
            colItemCode.ReadOnly = true;
            // 
            // colItemName
            // 
            colItemName.FillWeight = 110F;
            colItemName.HeaderText = "Item Name";
            colItemName.MinimumWidth = 6;
            colItemName.Name = "colItemName";
            colItemName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 90F;
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colUnit
            // 
            colUnit.FillWeight = 70F;
            colUnit.HeaderText = "Unit";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            // 
            // colQuantityInStock
            // 
            colQuantityInStock.FillWeight = 70F;
            colQuantityInStock.HeaderText = "Quantity";
            colQuantityInStock.MinimumWidth = 6;
            colQuantityInStock.Name = "colQuantityInStock";
            colQuantityInStock.ReadOnly = true;
            // 
            // colItemId
            // 
            colItemId.HeaderText = "Id";
            colItemId.MinimumWidth = 6;
            colItemId.Name = "colItemId";
            colItemId.ReadOnly = true;
            colItemId.Visible = false;
            // 
            // colReorderLevel
            // 
            colReorderLevel.HeaderText = "Reorder level";
            colReorderLevel.MinimumWidth = 6;
            colReorderLevel.Name = "colReorderLevel";
            colReorderLevel.ReadOnly = true;
            colReorderLevel.Visible = false;
            // 
            // InventoryControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 26, 28);
            Controls.Add(dgvInventory);
            Controls.Add(pnlForm);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "InventoryControl";
            Size = new Size(1257, 933);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Button btnAdditem;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlCard1;
        private Label lblTotal;
        private Label label4;
        private Panel pnlCard2;
        private Label lblLowStock;
        private Label label3;
        private Panel pnlCard3;
        private Label lblOFStock;
        private Label label2;
        private Panel pnlForm;
        private ComboBox cmbUnit;
        private ComboBox cmbCategory;
        private ComboBox cmbItemName;
        private Label label11;
        private TextBox txtQuantity;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtItemCode;
        private Label label10;
        private DataGridView dgvInventory;
        private TextBox txtReorderLevel;
        private DataGridViewTextBoxColumn colItemCode;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colQuantityInStock;
        private DataGridViewTextBoxColumn colItemId;
        private DataGridViewTextBoxColumn colReorderLevel;
    }
}
