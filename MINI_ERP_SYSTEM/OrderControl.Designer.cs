namespace MINI_ERP_SYSTEM
{
    partial class OrderControl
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
            btnNewOrder = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlCard1 = new Panel();
            this.lblOpenorder = new Label();
            label4 = new Label();
            pnlCard2 = new Panel();
            this.lblInProduction = new Label();
            label3 = new Label();
            pnlCard3 = new Panel();
            lblRtShip = new Label();
            label2 = new Label();
            pnlForm = new Panel();
            label11 = new Label();
            txtQuantity = new TextBox();
            txtStyle = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtOrderNo = new TextBox();
            label10 = new Label();
            dgvOrderProcessing = new DataGridView();
            colOrderNo = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colStyle = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colDeliveryDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            cmbStatus = new ComboBox();
            dtpDelivaryDate = new DateTimePicker();
            cmbCustomer = new ComboBox();
            pnlHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderProcessing).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnNewOrder);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1128, 89);
            pnlHeader.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(24, 54);
            label1.Name = "label1";
            label1.Size = new Size(190, 15);
            label1.TabIndex = 5;
            label1.Text = "Track Customers orders to Delivery";
            // 
            // btnNewOrder
            // 
            btnNewOrder.BackColor = Color.FromArgb(23, 98, 78);
            btnNewOrder.Cursor = Cursors.Hand;
            btnNewOrder.FlatAppearance.BorderSize = 0;
            btnNewOrder.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnNewOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnNewOrder.FlatStyle = FlatStyle.Flat;
            btnNewOrder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewOrder.ForeColor = Color.White;
            btnNewOrder.Location = new Point(924, 29);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(175, 40);
            btnNewOrder.TabIndex = 4;
            btnNewOrder.Text = "New Order";
            btnNewOrder.UseVisualStyleBackColor = false;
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
            lblEmployeeTitle.Size = new Size(253, 40);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Order Processing";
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
            tableLayoutPanel1.Size = new Size(1128, 162);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(this.lblOpenorder);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 8);
            pnlCard1.Margin = new Padding(0, 8, 8, 8);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(368, 146);
            pnlCard1.TabIndex = 5;
            // 
            // lblOpenorder
            // 
            this.lblOpenorder.AutoSize = true;
            this.lblOpenorder.BackColor = Color.Transparent;
            this.lblOpenorder.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblOpenorder.ForeColor = SystemColors.ButtonHighlight;
            this.lblOpenorder.Location = new Point(137, 52);
            this.lblOpenorder.Name = "lblOpenorder";
            this.lblOpenorder.Size = new Size(56, 45);
            this.lblOpenorder.TabIndex = 8;
            this.lblOpenorder.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(112, 16);
            label4.Name = "label4";
            label4.Size = new Size(105, 21);
            label4.TabIndex = 9;
            label4.Text = "Open Orders";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(this.lblInProduction);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(376, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(368, 146);
            pnlCard2.TabIndex = 6;
            // 
            // lblInProduction
            // 
            this.lblInProduction.AutoSize = true;
            this.lblInProduction.BackColor = Color.Transparent;
            this.lblInProduction.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.lblInProduction.ForeColor = SystemColors.ButtonHighlight;
            this.lblInProduction.Location = new Point(152, 47);
            this.lblInProduction.Name = "lblInProduction";
            this.lblInProduction.Size = new Size(56, 45);
            this.lblInProduction.TabIndex = 10;
            this.lblInProduction.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(122, 16);
            label3.Name = "label3";
            label3.Size = new Size(114, 21);
            label3.TabIndex = 11;
            label3.Text = "In Production";
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblRtShip);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(752, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(368, 146);
            pnlCard3.TabIndex = 7;
            // 
            // lblRtShip
            // 
            lblRtShip.AutoSize = true;
            lblRtShip.BackColor = Color.Transparent;
            lblRtShip.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRtShip.ForeColor = SystemColors.ButtonHighlight;
            lblRtShip.Location = new Point(154, 47);
            lblRtShip.Name = "lblRtShip";
            lblRtShip.Size = new Size(56, 45);
            lblRtShip.TabIndex = 12;
            lblRtShip.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(154, 16);
            label2.Name = "label2";
            label2.Size = new Size(115, 21);
            label2.TabIndex = 13;
            label2.Text = "Ready to Ship";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(cmbCustomer);
            pnlForm.Controls.Add(dtpDelivaryDate);
            pnlForm.Controls.Add(cmbStatus);
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtQuantity);
            pnlForm.Controls.Add(txtStyle);
            pnlForm.Controls.Add(label5);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtOrderNo);
            pnlForm.Controls.Add(label10);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(728, 251);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(400, 449);
            pnlForm.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(21, 3);
            label11.Name = "label11";
            label11.Size = new Size(109, 25);
            label11.TabIndex = 33;
            label11.Text = "New Order";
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
            // txtStyle
            // 
            txtStyle.BackColor = Color.FromArgb(36, 59, 64);
            txtStyle.BorderStyle = BorderStyle.FixedSingle;
            txtStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStyle.ForeColor = Color.White;
            txtStyle.Location = new Point(21, 167);
            txtStyle.Name = "txtStyle";
            txtStyle.Size = new Size(318, 25);
            txtStyle.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(21, 94);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 26;
            label5.Text = "Customer";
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
            label7.Size = new Size(76, 15);
            label7.TabIndex = 19;
            label7.Text = "Delivery Date";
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
            label8.Size = new Size(85, 15);
            label8.TabIndex = 15;
            label8.Text = "Style / Product";
            // 
            // txtOrderNo
            // 
            txtOrderNo.BackColor = Color.FromArgb(36, 59, 64);
            txtOrderNo.BorderStyle = BorderStyle.FixedSingle;
            txtOrderNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrderNo.ForeColor = Color.FromArgb(230, 241, 239);
            txtOrderNo.Location = new Point(21, 56);
            txtOrderNo.Name = "txtOrderNo";
            txtOrderNo.Size = new Size(318, 25);
            txtOrderNo.TabIndex = 8;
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
            label10.Text = "Order no";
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
            dgvOrderProcessing.Columns.AddRange(new DataGridViewColumn[] { colOrderNo, colCustomerName, colStyle, colQuantity, colDeliveryDate, colStatus });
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
            dgvOrderProcessing.Location = new Point(0, 251);
            dgvOrderProcessing.Name = "dgvOrderProcessing";
            dgvOrderProcessing.ReadOnly = true;
            dgvOrderProcessing.RowHeadersVisible = false;
            dgvOrderProcessing.RowTemplate.Height = 40;
            dgvOrderProcessing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderProcessing.Size = new Size(728, 449);
            dgvOrderProcessing.TabIndex = 18;
            // 
            // colOrderNo
            // 
            colOrderNo.FillWeight = 80F;
            colOrderNo.HeaderText = "Order no";
            colOrderNo.Name = "colOrderNo";
            colOrderNo.ReadOnly = true;
            // 
            // colCustomerName
            // 
            colCustomerName.FillWeight = 110F;
            colCustomerName.HeaderText = "Customer";
            colCustomerName.Name = "colCustomerName";
            colCustomerName.ReadOnly = true;
            // 
            // colStyle
            // 
            colStyle.FillWeight = 80F;
            colStyle.HeaderText = "Style";
            colStyle.Name = "colStyle";
            colStyle.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 60F;
            colQuantity.HeaderText = "Qty";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colDeliveryDate
            // 
            colDeliveryDate.FillWeight = 90F;
            colDeliveryDate.HeaderText = "Delivery";
            colDeliveryDate.Name = "colDeliveryDate";
            colDeliveryDate.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(36, 59, 64);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Production", "Ready to ship", "Delivered", "Cancelled" });
            cmbStatus.Location = new Point(21, 345);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(202, 25);
            cmbStatus.TabIndex = 35;
            // 
            // dtpDelivaryDate
            // 
            dtpDelivaryDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDelivaryDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpDelivaryDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpDelivaryDate.CalendarTrailingForeColor = Color.Gray;
            dtpDelivaryDate.Format = DateTimePickerFormat.Short;
            dtpDelivaryDate.Location = new Point(21, 286);
            dtpDelivaryDate.Name = "dtpDelivaryDate";
            dtpDelivaryDate.Size = new Size(200, 23);
            dtpDelivaryDate.TabIndex = 38;
            // 
            // cmbCustomer
            // 
            cmbCustomer.BackColor = Color.FromArgb(36, 59, 64);
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FlatStyle = FlatStyle.Flat;
            cmbCustomer.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCustomer.ForeColor = Color.White;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Items.AddRange(new object[] { "Customer 1", "Customer 2", "Customer 3" });
            cmbCustomer.Location = new Point(19, 112);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(202, 25);
            cmbCustomer.TabIndex = 39;
            // 
            // OrderControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 26, 28);
            Controls.Add(dgvOrderProcessing);
            Controls.Add(pnlForm);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pnlHeader);
            Name = "OrderControl";
            Size = new Size(1128, 700);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderProcessing).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Button btnNewOrder;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlCard1;
        private Label lblOpenorder;
        private Label label4;
        private Panel pnlCard2;
        private Label lblInProduction;
        private Label label3;
        private Panel pnlCard3;
        private Label lblRtShip;
        private Label label2;
        private Panel pnlForm;
        private Label label11;
        private TextBox txtQuantity;
        private TextBox txtStyle;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtOrderNo;
        private Label label10;
        private DataGridView dgvOrderProcessing;
        private DataGridViewTextBoxColumn colOrderNo;
        private DataGridViewTextBoxColumn colCustomerName;
        private DataGridViewTextBoxColumn colStyle;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colDeliveryDate;
        private DataGridViewTextBoxColumn colStatus;
        private ComboBox cmbStatus;
        private DateTimePicker dtpDelivaryDate;
        private ComboBox cmbCustomer;
    }
}
