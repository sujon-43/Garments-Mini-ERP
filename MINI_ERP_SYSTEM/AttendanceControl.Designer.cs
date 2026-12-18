namespace MINI_ERP_SYSTEM
{
    partial class AttendanceControl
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnMark = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tlpStats = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblLeave = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblAbsent = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblPresent = new Label();
            label4 = new Label();
            pnlBody = new Panel();
            dgvAttendance = new DataGridView();
            colEmpId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colDept = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlForm = new Panel();
            btnClear = new Button();
            btnSave = new Button();
            cmbStatus = new ComboBox();
            label9 = new Label();
            dtpCheckOut = new DateTimePicker();
            label7 = new Label();
            dtpCheckIn = new DateTimePicker();
            label6 = new Label();
            dtpDate = new DateTimePicker();
            label8 = new Label();
            txtEmpId = new TextBox();
            txtEmpName = new TextBox();
            label1 = new Label();
            label5 = new Label();
            pnlHeader.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).BeginInit();
            pnlForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(btnMark);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1239, 89);
            pnlHeader.TabIndex = 0;
            // 
            // btnMark
            // 
            btnMark.BackColor = Color.FromArgb(23, 98, 78);
            btnMark.Cursor = Cursors.Hand;
            btnMark.FlatAppearance.BorderSize = 0;
            btnMark.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnMark.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnMark.FlatStyle = FlatStyle.Flat;
            btnMark.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMark.ForeColor = Color.White;
            btnMark.Location = new Point(1016, 27);
            btnMark.Name = "btnMark";
            btnMark.Size = new Size(175, 40);
            btnMark.TabIndex = 4;
            btnMark.Text = "Mark Attendance";
            btnMark.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(18, 61);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(195, 15);
            lblEmployeeSubtitle.TabIndex = 2;
            lblEmployeeSubtitle.Text = "Track daily check-in and check-out.";
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(18, 14);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(164, 37);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Attendance";
            // 
            // tlpStats
            // 
            tlpStats.ColumnCount = 3;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpStats.Controls.Add(pnlCard3, 2, 0);
            tlpStats.Controls.Add(pnlCard2, 1, 0);
            tlpStats.Controls.Add(pnlCard1, 0, 0);
            tlpStats.Dock = DockStyle.Top;
            tlpStats.Location = new Point(0, 89);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpStats.Size = new Size(1239, 135);
            tlpStats.TabIndex = 8;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblLeave);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(825, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(406, 119);
            pnlCard3.TabIndex = 0;
            // 
            // lblLeave
            // 
            lblLeave.AutoSize = true;
            lblLeave.BackColor = Color.Transparent;
            lblLeave.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLeave.ForeColor = SystemColors.ButtonHighlight;
            lblLeave.Location = new Point(154, 47);
            lblLeave.Name = "lblLeave";
            lblLeave.Size = new Size(56, 45);
            lblLeave.TabIndex = 12;
            lblLeave.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(154, 16);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 13;
            label2.Text = "On Leave";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblAbsent);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(412, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(405, 119);
            pnlCard2.TabIndex = 0;
            // 
            // lblAbsent
            // 
            lblAbsent.AutoSize = true;
            lblAbsent.BackColor = Color.Transparent;
            lblAbsent.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAbsent.ForeColor = SystemColors.ButtonHighlight;
            lblAbsent.Location = new Point(152, 47);
            lblAbsent.Name = "lblAbsent";
            lblAbsent.Size = new Size(56, 45);
            lblAbsent.TabIndex = 10;
            lblAbsent.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(152, 16);
            label3.Name = "label3";
            label3.Size = new Size(99, 20);
            label3.TabIndex = 11;
            label3.Text = "Absent Today";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(lblPresent);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 8);
            pnlCard1.Margin = new Padding(0, 8, 8, 8);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(404, 119);
            pnlCard1.TabIndex = 0;
            // 
            // lblPresent
            // 
            lblPresent.AutoSize = true;
            lblPresent.BackColor = Color.Transparent;
            lblPresent.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPresent.ForeColor = SystemColors.ButtonHighlight;
            lblPresent.Location = new Point(137, 52);
            lblPresent.Name = "lblPresent";
            lblPresent.Size = new Size(56, 45);
            lblPresent.TabIndex = 8;
            lblPresent.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(137, 21);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 9;
            label4.Text = "Present Today";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(dgvAttendance);
            pnlBody.Controls.Add(pnlForm);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 224);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(0, 16, 0, 0);
            pnlBody.Size = new Size(1239, 588);
            pnlBody.TabIndex = 14;
            // 
            // dgvAttendance
            // 
            dgvAttendance.AllowUserToAddRows = false;
            dgvAttendance.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dgvAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendance.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvAttendance.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvAttendance.ColumnHeadersHeight = 45;
            dgvAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAttendance.Columns.AddRange(new DataGridViewColumn[] { colEmpId, colName, colDept, colCheckIn, colStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvAttendance.DefaultCellStyle = dataGridViewCellStyle6;
            dgvAttendance.Dock = DockStyle.Fill;
            dgvAttendance.EnableHeadersVisualStyles = false;
            dgvAttendance.GridColor = Color.FromArgb(41, 65, 59);
            dgvAttendance.Location = new Point(0, 16);
            dgvAttendance.Name = "dgvAttendance";
            dgvAttendance.ReadOnly = true;
            dgvAttendance.RowHeadersVisible = false;
            dgvAttendance.RowTemplate.Height = 40;
            dgvAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendance.Size = new Size(825, 572);
            dgvAttendance.TabIndex = 13;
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
            // colDept
            // 
            colDept.HeaderText = "Department";
            colDept.Name = "colDept";
            colDept.ReadOnly = true;
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check-in";
            colCheckIn.Name = "colCheckIn";
            colCheckIn.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(cmbStatus);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(dtpCheckOut);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(dtpCheckIn);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(dtpDate);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtEmpId);
            pnlForm.Controls.Add(txtEmpName);
            pnlForm.Controls.Add(label1);
            pnlForm.Controls.Add(label5);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(825, 16);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(414, 572);
            pnlForm.TabIndex = 0;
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
            btnClear.Location = new Point(232, 511);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(148, 48);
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
            btnSave.Location = new Point(24, 511);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(154, 48);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(36, 59, 64);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Present", "Absent", "Leave" });
            cmbStatus.Location = new Point(22, 453);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(202, 25);
            cmbStatus.TabIndex = 23;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(22, 422);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 22;
            label9.Text = "Status";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Format = DateTimePickerFormat.Time;
            dtpCheckOut.Location = new Point(22, 379);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.ShowUpDown = true;
            dtpCheckOut.Size = new Size(200, 23);
            dtpCheckOut.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(22, 336);
            label7.Name = "label7";
            label7.Size = new Size(92, 15);
            label7.TabIndex = 19;
            label7.Text = "Check-Out time";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Format = DateTimePickerFormat.Time;
            dtpCheckIn.Location = new Point(22, 294);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.ShowUpDown = true;
            dtpCheckIn.Size = new Size(200, 23);
            dtpCheckIn.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(24, 259);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 17;
            label6.Text = "Check-in time";
            label6.Click += label6_Click;
            // 
            // dtpDate
            // 
            dtpDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpDate.CalendarTrailingForeColor = Color.Gray;
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(22, 216);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(22, 181);
            label8.Name = "label8";
            label8.Size = new Size(34, 15);
            label8.TabIndex = 15;
            label8.Text = " Date";
            // 
            // txtEmpId
            // 
            txtEmpId.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpId.BorderStyle = BorderStyle.FixedSingle;
            txtEmpId.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpId.ForeColor = Color.White;
            txtEmpId.Location = new Point(22, 140);
            txtEmpId.Name = "txtEmpId";
            txtEmpId.Size = new Size(318, 25);
            txtEmpId.TabIndex = 8;
            // 
            // txtEmpName
            // 
            txtEmpName.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpName.BorderStyle = BorderStyle.FixedSingle;
            txtEmpName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpName.ForeColor = Color.White;
            txtEmpName.Location = new Point(22, 55);
            txtEmpName.Name = "txtEmpName";
            txtEmpName.ReadOnly = true;
            txtEmpName.Size = new Size(318, 25);
            txtEmpName.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 24);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 6;
            label1.Text = "Employee Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(22, 104);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 5;
            label5.Text = "Employee ID";
            // 
            // AttendanceControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(19, 28, 27);
            Controls.Add(pnlBody);
            Controls.Add(tlpStats);
            Controls.Add(pnlHeader);
            Name = "AttendanceControl";
            Size = new Size(1239, 812);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpStats.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAttendance).EndInit();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private Button btnMark;
        private TableLayoutPanel tlpStats;
        private Panel pnlCard2;
        private Panel pnlCard1;
        private Panel pnlCard3;
        private Label lblPresent;
        private Label label4;
        private Label lblLeave;
        private Label label2;
        private Label lblAbsent;
        private Label label3;
        private Panel pnlBody;
        private Panel pnlForm;
        private TextBox txtEmpId;
        private TextBox txtEmpName;
        private Label label1;
        private Label label5;
        private Label label6;
        private DateTimePicker dtpDate;
        private Label label8;
        private Label label9;
        private DateTimePicker dtpCheckOut;
        private Label label7;
        private DateTimePicker dtpCheckIn;
        private ComboBox cmbStatus;
        private Button btnClear;
        private Button btnSave;
        private DataGridView dgvAttendance;
        private DataGridViewTextBoxColumn colEmpId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colDept;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colStatus;
    }
}
