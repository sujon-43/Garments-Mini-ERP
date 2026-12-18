namespace MINI_ERP_SYSTEM
{
    partial class PayrollControl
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
            btnGenerate = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tlpStats = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblPending = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblPaid = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblTotal = new Label();
            label4 = new Label();
            pnlForm = new Panel();
            cmbPayStatus = new ComboBox();
            txtDeduction = new TextBox();
            txtOvertime = new TextBox();
            txtBasic = new TextBox();
            label1 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            cmbMonth = new ComboBox();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtEmpId = new TextBox();
            label5 = new Label();
            dgvPayroll = new DataGridView();
            colEmpId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colBasic = new DataGridViewTextBoxColumn();
            colOvertime = new DataGridViewTextBoxColumn();
            colNetPay = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayroll).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(btnGenerate);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1222, 89);
            pnlHeader.TabIndex = 1;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(23, 98, 78);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnGenerate.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(1016, 27);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(175, 40);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Genarate payroll";
            btnGenerate.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(18, 63);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(200, 15);
            lblEmployeeSubtitle.TabIndex = 2;
            lblEmployeeSubtitle.Text = "Calculate and track monthly salaries.";
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(18, 14);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(112, 40);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Payroll";
            // 
            // tlpStats
            // 
            tlpStats.ColumnCount = 3;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStats.Controls.Add(pnlCard3, 2, 0);
            tlpStats.Controls.Add(pnlCard2, 1, 0);
            tlpStats.Controls.Add(pnlCard1, 0, 0);
            tlpStats.Dock = DockStyle.Top;
            tlpStats.Location = new Point(0, 89);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpStats.Size = new Size(1222, 129);
            tlpStats.TabIndex = 5;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblPending);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(814, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(400, 113);
            pnlCard3.TabIndex = 3;
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.ForeColor = SystemColors.ButtonHighlight;
            lblPending.Location = new Point(154, 47);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(56, 45);
            lblPending.TabIndex = 12;
            lblPending.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(154, 16);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 13;
            label2.Text = "Pending";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblPaid);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(407, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(399, 113);
            pnlCard2.TabIndex = 2;
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.BackColor = Color.Transparent;
            lblPaid.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaid.ForeColor = SystemColors.ButtonHighlight;
            lblPaid.Location = new Point(152, 47);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(56, 45);
            lblPaid.TabIndex = 10;
            lblPaid.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(152, 16);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 11;
            label3.Text = "Paid";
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
            pnlCard1.Size = new Size(399, 113);
            pnlCard1.TabIndex = 1;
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
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(137, 21);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 9;
            label4.Text = "Total Payroll";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(cmbPayStatus);
            pnlForm.Controls.Add(txtDeduction);
            pnlForm.Controls.Add(txtOvertime);
            pnlForm.Controls.Add(txtBasic);
            pnlForm.Controls.Add(label1);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(cmbMonth);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtEmpId);
            pnlForm.Controls.Add(label5);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(814, 218);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(408, 574);
            pnlForm.TabIndex = 6;
            // 
            // cmbPayStatus
            // 
            cmbPayStatus.BackColor = Color.FromArgb(36, 59, 64);
            cmbPayStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayStatus.FlatStyle = FlatStyle.Flat;
            cmbPayStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPayStatus.ForeColor = Color.White;
            cmbPayStatus.FormattingEnabled = true;
            cmbPayStatus.Items.AddRange(new object[] { "Paid", "Pending" });
            cmbPayStatus.Location = new Point(24, 402);
            cmbPayStatus.Name = "cmbPayStatus";
            cmbPayStatus.Size = new Size(202, 25);
            cmbPayStatus.TabIndex = 30;
            // 
            // txtDeduction
            // 
            txtDeduction.BackColor = Color.FromArgb(36, 59, 64);
            txtDeduction.BorderStyle = BorderStyle.FixedSingle;
            txtDeduction.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDeduction.ForeColor = Color.White;
            txtDeduction.Location = new Point(24, 257);
            txtDeduction.Name = "txtDeduction";
            txtDeduction.ReadOnly = true;
            txtDeduction.Size = new Size(318, 25);
            txtDeduction.TabIndex = 29;
            // 
            // txtOvertime
            // 
            txtOvertime.BackColor = Color.FromArgb(36, 59, 64);
            txtOvertime.BorderStyle = BorderStyle.FixedSingle;
            txtOvertime.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOvertime.ForeColor = Color.White;
            txtOvertime.Location = new Point(24, 185);
            txtOvertime.Name = "txtOvertime";
            txtOvertime.ReadOnly = true;
            txtOvertime.Size = new Size(318, 25);
            txtOvertime.TabIndex = 28;
            // 
            // txtBasic
            // 
            txtBasic.BackColor = Color.FromArgb(36, 59, 64);
            txtBasic.BorderStyle = BorderStyle.FixedSingle;
            txtBasic.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBasic.ForeColor = Color.White;
            txtBasic.Location = new Point(22, 116);
            txtBasic.Name = "txtBasic";
            txtBasic.ReadOnly = true;
            txtBasic.Size = new Size(318, 25);
            txtBasic.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.White;
            label1.Location = new Point(24, 86);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 26;
            label1.Text = "Basic salary";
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
            btnClear.Location = new Point(21, 455);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(148, 41);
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
            btnSave.Location = new Point(225, 455);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(154, 41);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // cmbMonth
            // 
            cmbMonth.BackColor = Color.FromArgb(36, 59, 64);
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonth.FlatStyle = FlatStyle.Flat;
            cmbMonth.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMonth.ForeColor = Color.White;
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cmbMonth.Location = new Point(24, 328);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(202, 25);
            cmbMonth.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(24, 369);
            label9.Name = "label9";
            label9.Size = new Size(88, 15);
            label9.TabIndex = 22;
            label9.Text = "Payment status";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(24, 299);
            label7.Name = "label7";
            label7.Size = new Size(43, 15);
            label7.TabIndex = 19;
            label7.Text = "Month";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(21, 226);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 17;
            label6.Text = "Deductions";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(21, 155);
            label8.Name = "label8";
            label8.Size = new Size(89, 15);
            label8.TabIndex = 15;
            label8.Text = "Overtime hours";
            // 
            // txtEmpId
            // 
            txtEmpId.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpId.BorderStyle = BorderStyle.FixedSingle;
            txtEmpId.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpId.ForeColor = Color.FromArgb(230, 241, 239);
            txtEmpId.Location = new Point(24, 44);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.Size = new Size(318, 25);
            txtEmpId.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(22, 13);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 5;
            label5.Text = "Employee ID";
            // 
            // dgvPayroll
            // 
            dgvPayroll.AllowUserToAddRows = false;
            dgvPayroll.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvPayroll.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayroll.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvPayroll.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPayroll.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPayroll.ColumnHeadersHeight = 45;
            dgvPayroll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPayroll.Columns.AddRange(new DataGridViewColumn[] { colEmpId, colName, colBasic, colOvertime, colNetPay, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPayroll.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPayroll.Dock = DockStyle.Fill;
            dgvPayroll.EnableHeadersVisualStyles = false;
            dgvPayroll.GridColor = Color.FromArgb(41, 65, 59);
            dgvPayroll.Location = new Point(0, 218);
            dgvPayroll.Name = "dgvPayroll";
            dgvPayroll.ReadOnly = true;
            dgvPayroll.RowHeadersVisible = false;
            dgvPayroll.RowTemplate.Height = 40;
            dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayroll.Size = new Size(814, 574);
            dgvPayroll.TabIndex = 14;
            // 
            // colEmpId
            // 
            colEmpId.HeaderText = "Emp ID";
            colEmpId.Name = "colEmpId";
            colEmpId.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colBasic
            // 
            colBasic.HeaderText = "Basic";
            colBasic.Name = "colBasic";
            colBasic.ReadOnly = true;
            // 
            // colOvertime
            // 
            colOvertime.HeaderText = "Overtime";
            colOvertime.Name = "colOvertime";
            colOvertime.ReadOnly = true;
            // 
            // colNetPay
            // 
            colNetPay.HeaderText = "Net Pay";
            colNetPay.Name = "colNetPay";
            colNetPay.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // PayrollControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(19, 28, 27);
            Controls.Add(dgvPayroll);
            Controls.Add(pnlForm);
            Controls.Add(tlpStats);
            Controls.Add(pnlHeader);
            Name = "PayrollControl";
            Size = new Size(1222, 792);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpStats.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayroll).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnGenerate;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private TableLayoutPanel tlpStats;
        private Panel pnlCard1;
        private Label lblTotal;
        private Label label4;
        private Panel pnlCard2;
        private Label lblPaid;
        private Label label3;
        private Panel pnlCard3;
        private Label lblPending;
        private Label label2;
        private Panel pnlForm;
        private Button btnClear;
        private Button btnSave;
        private ComboBox cmbMonth;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtEmpId;
        private Label label5;
        private TextBox txtBasic;
        private Label label1;
        private TextBox txtDeduction;
        private TextBox txtOvertime;
        private ComboBox cmbPayStatus;
        private DataGridView dgvPayroll;
        private DataGridViewTextBoxColumn colEmpId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBasic;
        private DataGridViewTextBoxColumn colOvertime;
        private DataGridViewTextBoxColumn colNetPay;
        private DataGridViewTextBoxColumn colStatus;
    }
}
