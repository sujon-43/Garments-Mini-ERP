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
            dtpBatchDate = new DateTimePicker();
            cboline = new ComboBox();
            cboStage = new ComboBox();
            cmbOrderNo = new ComboBox();
            label11 = new Label();
            txtQuantityDone = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtBatchNo = new TextBox();
            label10 = new Label();
            dgvOrderProcessing = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dgvOrderProcessing).BeginInit();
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
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 89);
            pnlHeader.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(24, 54);
            label1.Name = "label1";
            label1.Size = new Size(170, 15);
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
            btnAdditem.Location = new Point(894, 29);
            btnAdditem.Name = "btnAdditem";
            btnAdditem.Size = new Size(175, 40);
            btnAdditem.TabIndex = 4;
            btnAdditem.Text = "Add Item";
            btnAdditem.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(18, 63);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(0, 15);
            lblEmployeeSubtitle.TabIndex = 2;
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(18, 14);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(152, 40);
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
            tableLayoutPanel1.Location = new Point(0, 89);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1100, 153);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblOFStock);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(732, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(360, 137);
            pnlCard3.TabIndex = 9;
            // 
            // lblOFStock
            // 
            lblOFStock.AutoSize = true;
            lblOFStock.BackColor = Color.Transparent;
            lblOFStock.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOFStock.ForeColor = SystemColors.ButtonHighlight;
            lblOFStock.Location = new Point(140, 52);
            lblOFStock.Name = "lblOFStock";
            lblOFStock.Size = new Size(56, 45);
            lblOFStock.TabIndex = 12;
            lblOFStock.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(113, 22);
            label2.Name = "label2";
            label2.Size = new Size(124, 25);
            label2.TabIndex = 13;
            label2.Text = "Out of Stock";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblLowStock);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(366, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(358, 137);
            pnlCard2.TabIndex = 8;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.BackColor = Color.Transparent;
            lblLowStock.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = SystemColors.ButtonHighlight;
            lblLowStock.Location = new Point(159, 52);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(56, 45);
            lblLowStock.TabIndex = 10;
            lblLowStock.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(140, 22);
            label3.Name = "label3";
            label3.Size = new Size(104, 25);
            label3.TabIndex = 11;
            label3.Text = "Low Stock";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(lblTotal);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 8);
            pnlCard1.Margin = new Padding(0, 8, 8, 8);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(358, 137);
            pnlCard1.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.ButtonHighlight;
            lblTotal.Location = new Point(137, 52);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(56, 45);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(126, 20);
            label4.Name = "label4";
            label4.Size = new Size(108, 25);
            label4.TabIndex = 9;
            label4.Text = "Total Items";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(dtpBatchDate);
            pnlForm.Controls.Add(cboline);
            pnlForm.Controls.Add(cboStage);
            pnlForm.Controls.Add(cmbOrderNo);
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtQuantityDone);
            pnlForm.Controls.Add(label5);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtBatchNo);
            pnlForm.Controls.Add(label10);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(700, 242);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(400, 458);
            pnlForm.TabIndex = 12;
            // 
            // dtpBatchDate
            // 
            dtpBatchDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpBatchDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpBatchDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpBatchDate.CalendarTrailingForeColor = Color.Gray;
            dtpBatchDate.Format = DateTimePickerFormat.Short;
            dtpBatchDate.Location = new Point(19, 356);
            dtpBatchDate.Name = "dtpBatchDate";
            dtpBatchDate.Size = new Size(200, 23);
            dtpBatchDate.TabIndex = 37;
            // 
            // cboline
            // 
            cboline.BackColor = Color.FromArgb(36, 59, 64);
            cboline.DropDownStyle = ComboBoxStyle.DropDownList;
            cboline.FlatStyle = FlatStyle.Flat;
            cboline.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboline.ForeColor = Color.White;
            cboline.FormattingEnabled = true;
            cboline.Items.AddRange(new object[] { "Meter", "Yard", "Kg", "Piece", "Dozen", "Roll", "Cone", "Box" });
            cboline.Location = new Point(21, 224);
            cboline.Name = "cboline";
            cboline.Size = new Size(202, 25);
            cboline.TabIndex = 36;
            // 
            // cboStage
            // 
            cboStage.BackColor = Color.FromArgb(36, 59, 64);
            cboStage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStage.FlatStyle = FlatStyle.Flat;
            cboStage.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboStage.ForeColor = Color.White;
            cboStage.FormattingEnabled = true;
            cboStage.Items.AddRange(new object[] { "Cutting", "Finishing", "Sewing" });
            cboStage.Location = new Point(21, 178);
            cboStage.Name = "cboStage";
            cboStage.Size = new Size(202, 25);
            cboStage.TabIndex = 35;
            // 
            // cmbOrderNo
            // 
            cmbOrderNo.BackColor = Color.FromArgb(36, 59, 64);
            cmbOrderNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrderNo.FlatStyle = FlatStyle.Flat;
            cmbOrderNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbOrderNo.ForeColor = Color.White;
            cmbOrderNo.FormattingEnabled = true;
            cmbOrderNo.Items.AddRange(new object[] { "Present", "Absent", "Leave" });
            cmbOrderNo.Location = new Point(21, 121);
            cmbOrderNo.Name = "cmbOrderNo";
            cmbOrderNo.Size = new Size(202, 25);
            cmbOrderNo.TabIndex = 34;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(21, 3);
            label11.Name = "label11";
            label11.Size = new Size(106, 25);
            label11.TabIndex = 33;
            label11.Text = "New Batch";
            // 
            // txtQuantityDone
            // 
            txtQuantityDone.BackColor = Color.FromArgb(36, 59, 64);
            txtQuantityDone.BorderStyle = BorderStyle.FixedSingle;
            txtQuantityDone.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantityDone.ForeColor = Color.White;
            txtQuantityDone.Location = new Point(21, 286);
            txtQuantityDone.Name = "txtQuantityDone";
            txtQuantityDone.Size = new Size(318, 25);
            txtQuantityDone.TabIndex = 31;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(21, 94);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 26;
            label5.Text = "Order No";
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
            btnClear.Location = new Point(173, 394);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(109, 41);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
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
            btnSave.Location = new Point(21, 394);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(105, 41);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(21, 327);
            label9.Name = "label9";
            label9.Size = new Size(31, 15);
            label9.TabIndex = 22;
            label9.Text = "Date";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(19, 268);
            label7.Name = "label7";
            label7.Size = new Size(84, 15);
            label7.TabIndex = 19;
            label7.Text = "Quantity Done";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(21, 206);
            label6.Name = "label6";
            label6.Size = new Size(29, 15);
            label6.TabIndex = 17;
            label6.Text = "Line";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(21, 149);
            label8.Name = "label8";
            label8.Size = new Size(36, 15);
            label8.TabIndex = 15;
            label8.Text = "Stage";
            // 
            // txtBatchNo
            // 
            txtBatchNo.BackColor = Color.FromArgb(36, 59, 64);
            txtBatchNo.BorderStyle = BorderStyle.FixedSingle;
            txtBatchNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBatchNo.ForeColor = Color.FromArgb(230, 241, 239);
            txtBatchNo.Location = new Point(21, 56);
            txtBatchNo.Name = "txtBatchNo";
            txtBatchNo.Size = new Size(318, 25);
            txtBatchNo.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(21, 38);
            label10.Name = "label10";
            label10.Size = new Size(54, 15);
            label10.TabIndex = 5;
            label10.Text = "Batch no";
            // 
            // dgvOrderProcessing
            // 
            dgvOrderProcessing.AllowUserToAddRows = false;
            dgvOrderProcessing.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvOrderProcessing.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvOrderProcessing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderProcessing.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvOrderProcessing.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvOrderProcessing.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvOrderProcessing.ColumnHeadersHeight = 45;
            dgvOrderProcessing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOrderProcessing.Columns.AddRange(new DataGridViewColumn[] { colItemCode, colItemName, colCategory, colUnit, colQuantityInStock, colItemId, colReorderLevel });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvOrderProcessing.DefaultCellStyle = dataGridViewCellStyle3;
            dgvOrderProcessing.Dock = DockStyle.Fill;
            dgvOrderProcessing.EnableHeadersVisualStyles = false;
            dgvOrderProcessing.GridColor = Color.FromArgb(41, 65, 59);
            dgvOrderProcessing.Location = new Point(0, 242);
            dgvOrderProcessing.Name = "dgvOrderProcessing";
            dgvOrderProcessing.ReadOnly = true;
            dgvOrderProcessing.RowHeadersVisible = false;
            dgvOrderProcessing.RowTemplate.Height = 40;
            dgvOrderProcessing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderProcessing.Size = new Size(700, 458);
            dgvOrderProcessing.TabIndex = 20;
            // 
            // colItemCode
            // 
            colItemCode.FillWeight = 80F;
            colItemCode.HeaderText = "Code";
            colItemCode.Name = "colItemCode";
            colItemCode.ReadOnly = true;
            // 
            // colItemName
            // 
            colItemName.FillWeight = 110F;
            colItemName.HeaderText = "Item";
            colItemName.Name = "colItemName";
            colItemName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 90F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colUnit
            // 
            colUnit.FillWeight = 70F;
            colUnit.HeaderText = "Unit";
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            // 
            // colQuantityInStock
            // 
            colQuantityInStock.FillWeight = 70F;
            colQuantityInStock.HeaderText = "In stock";
            colQuantityInStock.Name = "colQuantityInStock";
            colQuantityInStock.ReadOnly = true;
            // 
            // colItemId
            // 
            colItemId.HeaderText = "Id";
            colItemId.Name = "colItemId";
            colItemId.ReadOnly = true;
            colItemId.Visible = false;
            // 
            // colReorderLevel
            // 
            colReorderLevel.HeaderText = "Reorder level";
            colReorderLevel.Name = "colReorderLevel";
            colReorderLevel.ReadOnly = true;
            colReorderLevel.Visible = false;
            // 
            // InventoryControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 26, 28);
            Controls.Add(dgvOrderProcessing);
            Controls.Add(pnlForm);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pnlHeader);
            Name = "InventoryControl";
            Size = new Size(1100, 700);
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
            ((System.ComponentModel.ISupportInitialize)dgvOrderProcessing).EndInit();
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
        private DateTimePicker dtpBatchDate;
        private ComboBox cboline;
        private ComboBox cboStage;
        private ComboBox cmbOrderNo;
        private Label label11;
        private TextBox txtQuantityDone;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtBatchNo;
        private Label label10;
        private DataGridView dgvOrderProcessing;
        private DataGridViewTextBoxColumn colItemCode;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colQuantityInStock;
        private DataGridViewTextBoxColumn colItemId;
        private DataGridViewTextBoxColumn colReorderLevel;
    }
}
