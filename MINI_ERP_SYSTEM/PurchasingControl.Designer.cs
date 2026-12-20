namespace MINI_ERP_SYSTEM
{
    partial class PurchasingControl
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
            btnNewPurchase = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblRecived = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblPending = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblPos = new Label();
            label4 = new Label();
            pnlForm = new Panel();
            label11 = new Label();
            txtQuantity = new TextBox();
            txtItem = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtPono = new TextBox();
            label10 = new Label();
            dgvPurchasing = new DataGridView();
            colPoNo = new DataGridViewTextBoxColumn();
            colSupplierName = new DataGridViewTextBoxColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            cmbSupplier = new ComboBox();
            cmbStatus = new ComboBox();
            dtpExpectedDate = new DateTimePicker();
            pnlHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchasing).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnNewPurchase);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1153, 89);
            pnlHeader.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(24, 54);
            label1.Name = "label1";
            label1.Size = new Size(173, 15);
            label1.TabIndex = 5;
            label1.Text = "Raise and track purchase orders";
            // 
            // btnNewPurchase
            // 
            btnNewPurchase.BackColor = Color.FromArgb(23, 98, 78);
            btnNewPurchase.Cursor = Cursors.Hand;
            btnNewPurchase.FlatAppearance.BorderSize = 0;
            btnNewPurchase.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnNewPurchase.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnNewPurchase.FlatStyle = FlatStyle.Flat;
            btnNewPurchase.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewPurchase.ForeColor = Color.White;
            btnNewPurchase.Location = new Point(955, 29);
            btnNewPurchase.Name = "btnNewPurchase";
            btnNewPurchase.Size = new Size(175, 40);
            btnNewPurchase.TabIndex = 4;
            btnNewPurchase.Text = "New Purchase";
            btnNewPurchase.UseVisualStyleBackColor = false;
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
            lblEmployeeTitle.Size = new Size(169, 40);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Purchasing";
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
            tableLayoutPanel1.Size = new Size(1153, 138);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblRecived);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(768, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(377, 122);
            pnlCard3.TabIndex = 6;
            // 
            // lblRecived
            // 
            lblRecived.AutoSize = true;
            lblRecived.BackColor = Color.Transparent;
            lblRecived.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecived.ForeColor = SystemColors.ButtonHighlight;
            lblRecived.Location = new Point(154, 47);
            lblRecived.Name = "lblRecived";
            lblRecived.Size = new Size(56, 45);
            lblRecived.TabIndex = 12;
            lblRecived.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(154, 16);
            label2.Name = "label2";
            label2.Size = new Size(79, 21);
            label2.TabIndex = 13;
            label2.Text = "Received";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblPending);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(384, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(376, 122);
            pnlCard2.TabIndex = 5;
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.ForeColor = SystemColors.ButtonHighlight;
            lblPending.Location = new Point(152, 47);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(56, 45);
            lblPending.TabIndex = 10;
            lblPending.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(122, 16);
            label3.Name = "label3";
            label3.Size = new Size(143, 21);
            label3.TabIndex = 11;
            label3.Text = "Pending Delivery";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(lblPos);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 8);
            pnlCard1.Margin = new Padding(0, 8, 8, 8);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(376, 122);
            pnlCard1.TabIndex = 4;
            // 
            // lblPos
            // 
            lblPos.AutoSize = true;
            lblPos.BackColor = Color.Transparent;
            lblPos.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPos.ForeColor = SystemColors.ButtonHighlight;
            lblPos.Location = new Point(137, 52);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(56, 45);
            lblPos.TabIndex = 8;
            lblPos.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(112, 16);
            label4.Name = "label4";
            label4.Size = new Size(84, 21);
            label4.TabIndex = 9;
            label4.Text = "Open POs";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(dtpExpectedDate);
            pnlForm.Controls.Add(cmbStatus);
            pnlForm.Controls.Add(cmbSupplier);
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtQuantity);
            pnlForm.Controls.Add(txtItem);
            pnlForm.Controls.Add(label5);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtPono);
            pnlForm.Controls.Add(label10);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(753, 227);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(400, 473);
            pnlForm.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(21, 3);
            label11.Name = "label11";
            label11.Size = new Size(137, 25);
            label11.TabIndex = 33;
            label11.Text = "New Purchase";
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.FromArgb(36, 59, 64);
            txtQuantity.BorderStyle = BorderStyle.FixedSingle;
            txtQuantity.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.ForeColor = Color.White;
            txtQuantity.Location = new Point(21, 224);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(318, 25);
            txtQuantity.TabIndex = 29;
            // 
            // txtItem
            // 
            txtItem.BackColor = Color.FromArgb(36, 59, 64);
            txtItem.BorderStyle = BorderStyle.FixedSingle;
            txtItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtItem.ForeColor = Color.White;
            txtItem.Location = new Point(21, 167);
            txtItem.Name = "txtItem";
            txtItem.Size = new Size(318, 25);
            txtItem.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(21, 94);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 26;
            label5.Text = "Supplier";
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
            label9.Location = new Point(19, 327);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 22;
            label9.Text = "Status";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(19, 268);
            label7.Name = "label7";
            label7.Size = new Size(81, 15);
            label7.TabIndex = 19;
            label7.Text = "Expected Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(21, 206);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 17;
            label6.Text = "Quantity";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(21, 149);
            label8.Name = "label8";
            label8.Size = new Size(31, 15);
            label8.TabIndex = 15;
            label8.Text = "Item";
            // 
            // txtPono
            // 
            txtPono.BackColor = Color.FromArgb(36, 59, 64);
            txtPono.BorderStyle = BorderStyle.FixedSingle;
            txtPono.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPono.ForeColor = Color.FromArgb(230, 241, 239);
            txtPono.Location = new Point(21, 56);
            txtPono.Name = "txtPono";
            txtPono.Size = new Size(318, 25);
            txtPono.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(21, 38);
            label10.Name = "label10";
            label10.Size = new Size(40, 15);
            label10.TabIndex = 5;
            label10.Text = "PO no";
            // 
            // dgvPurchasing
            // 
            dgvPurchasing.AllowUserToAddRows = false;
            dgvPurchasing.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvPurchasing.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPurchasing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchasing.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvPurchasing.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPurchasing.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPurchasing.ColumnHeadersHeight = 45;
            dgvPurchasing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPurchasing.Columns.AddRange(new DataGridViewColumn[] { colPoNo, colSupplierName, colItemName, colQuantity, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPurchasing.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPurchasing.Dock = DockStyle.Fill;
            dgvPurchasing.EnableHeadersVisualStyles = false;
            dgvPurchasing.GridColor = Color.FromArgb(41, 65, 59);
            dgvPurchasing.Location = new Point(0, 227);
            dgvPurchasing.Name = "dgvPurchasing";
            dgvPurchasing.ReadOnly = true;
            dgvPurchasing.RowHeadersVisible = false;
            dgvPurchasing.RowTemplate.Height = 40;
            dgvPurchasing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchasing.Size = new Size(753, 473);
            dgvPurchasing.TabIndex = 17;
            // 
            // colPoNo
            // 
            colPoNo.FillWeight = 80F;
            colPoNo.HeaderText = "PO no";
            colPoNo.Name = "colPoNo";
            colPoNo.ReadOnly = true;
            // 
            // colSupplierName
            // 
            colSupplierName.FillWeight = 110F;
            colSupplierName.HeaderText = "Supplier";
            colSupplierName.Name = "colSupplierName";
            colSupplierName.ReadOnly = true;
            // 
            // colItemName
            // 
            colItemName.FillWeight = 110F;
            colItemName.HeaderText = "Item";
            colItemName.Name = "colItemName";
            colItemName.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 60F;
            colQuantity.HeaderText = "Qty";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // cmbSupplier
            // 
            cmbSupplier.BackColor = Color.FromArgb(36, 59, 64);
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FlatStyle = FlatStyle.Flat;
            cmbSupplier.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSupplier.ForeColor = Color.White;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Items.AddRange(new object[] { "Present", "Absent", "Leave" });
            cmbSupplier.Location = new Point(23, 112);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(202, 25);
            cmbSupplier.TabIndex = 35;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(36, 59, 64);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "Received", "Cancelled" });
            cmbStatus.Location = new Point(19, 345);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(202, 25);
            cmbStatus.TabIndex = 36;
            // 
            // dtpExpectedDate
            // 
            dtpExpectedDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpExpectedDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpExpectedDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpExpectedDate.CalendarTrailingForeColor = Color.Gray;
            dtpExpectedDate.Format = DateTimePickerFormat.Short;
            dtpExpectedDate.Location = new Point(21, 286);
            dtpExpectedDate.Name = "dtpExpectedDate";
            dtpExpectedDate.Size = new Size(200, 23);
            dtpExpectedDate.TabIndex = 38;
            // 
            // PurchasingControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 26, 28);
            Controls.Add(dgvPurchasing);
            Controls.Add(pnlForm);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pnlHeader);
            Name = "PurchasingControl";
            Size = new Size(1153, 700);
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
            ((System.ComponentModel.ISupportInitialize)dgvPurchasing).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Button btnNewPurchase;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlCard1;
        private Label lblPos;
        private Label label4;
        private Panel pnlCard2;
        private Label lblPending;
        private Label label3;
        private Panel pnlCard3;
        private Label lblRecived;
        private Label label2;
        private Panel pnlForm;
        private Label label11;
        private TextBox txtQuantity;
        private TextBox txtItem;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtPono;
        private Label label10;
        private DataGridView dgvPurchasing;
        private DataGridViewTextBoxColumn colPoNo;
        private DataGridViewTextBoxColumn colSupplierName;
        private DataGridViewTextBoxColumn colItemName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colStatus;
        private ComboBox cmbStatus;
        private ComboBox cmbSupplier;
        private DateTimePicker dtpExpectedDate;
    }
}
