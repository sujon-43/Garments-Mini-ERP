namespace MINI_ERP_SYSTEM
{
    partial class DepartmentControl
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnAddDepartment = new Button();
            pnlTotalDepartments = new Panel();
            lblTotalDescription = new Label();
            lblTotalCount = new Label();
            lblTotalTitle = new Label();
            pnlTotalEmployees = new Panel();
            label2 = new Label();
            lblEmployeeCount = new Label();
            label4 = new Label();
            pnlActiveDepartments = new Panel();
            label5 = new Label();
            lblActiveCount = new Label();
            label7 = new Label();
            pnlInactiveDepartments = new Panel();
            label8 = new Label();
            lblInactiveCount = new Label();
            label10 = new Label();
            pnlDepartmentList = new Panel();
            dgvDepartments = new DataGridView();
            colDepartmentID = new DataGridViewTextBoxColumn();
            colDepartmentName = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colDepartmentHead = new DataGridViewTextBoxColumn();
            colEmployees = new DataGridViewTextBoxColumn();
            label3 = new Label();
            lblDepartmentListTitle = new Label();
            pnlTotalDepartments.SuspendLayout();
            pnlTotalEmployees.SuspendLayout();
            pnlActiveDepartments.SuspendLayout();
            pnlInactiveDepartments.SuspendLayout();
            pnlDepartmentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(98, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(352, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tDepartment Management";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.ForeColor = Color.FromArgb(167, 189, 181);
            lblSubtitle.Location = new Point(98, 55);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(271, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage and organize your company departments";
            // 
            // btnAddDepartment
            // 
            btnAddDepartment.BackColor = Color.FromArgb(8, 123, 87);
            btnAddDepartment.Cursor = Cursors.Hand;
            btnAddDepartment.FlatStyle = FlatStyle.Flat;
            btnAddDepartment.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddDepartment.ForeColor = Color.White;
            btnAddDepartment.Location = new Point(1130, 28);
            btnAddDepartment.Name = "btnAddDepartment";
            btnAddDepartment.Size = new Size(160, 42);
            btnAddDepartment.TabIndex = 2;
            btnAddDepartment.Text = "+ Add Department";
            btnAddDepartment.UseVisualStyleBackColor = false;
            btnAddDepartment.Click += btnAddDepartment_Click;
            // 
            // pnlTotalDepartments
            // 
            pnlTotalDepartments.BackColor = Color.FromArgb(23, 42, 39);
            pnlTotalDepartments.Controls.Add(lblTotalDescription);
            pnlTotalDepartments.Controls.Add(lblTotalCount);
            pnlTotalDepartments.Controls.Add(lblTotalTitle);
            pnlTotalDepartments.Location = new Point(98, 115);
            pnlTotalDepartments.Name = "pnlTotalDepartments";
            pnlTotalDepartments.Size = new Size(220, 120);
            pnlTotalDepartments.TabIndex = 3;
            // 
            // lblTotalDescription
            // 
            lblTotalDescription.AutoSize = true;
            lblTotalDescription.ForeColor = Color.FromArgb(167, 189, 181);
            lblTotalDescription.Location = new Point(15, 85);
            lblTotalDescription.Name = "lblTotalDescription";
            lblTotalDescription.Size = new Size(146, 15);
            lblTotalDescription.TabIndex = 6;
            lblTotalDescription.Text = "\tAll registered departments";
            // 
            // lblTotalCount
            // 
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCount.ForeColor = Color.White;
            lblTotalCount.Location = new Point(15, 40);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(56, 45);
            lblTotalCount.TabIndex = 5;
            lblTotalCount.Text = "08";
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalTitle.ForeColor = Color.FromArgb(167, 189, 181);
            lblTotalTitle.Location = new Point(15, 15);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(130, 15);
            lblTotalTitle.TabIndex = 4;
            lblTotalTitle.Text = "TOTAL DEPARTMENTS";
            // 
            // pnlTotalEmployees
            // 
            pnlTotalEmployees.BackColor = Color.FromArgb(23, 42, 39);
            pnlTotalEmployees.Controls.Add(label2);
            pnlTotalEmployees.Controls.Add(lblEmployeeCount);
            pnlTotalEmployees.Controls.Add(label4);
            pnlTotalEmployees.Location = new Point(427, 115);
            pnlTotalEmployees.Name = "pnlTotalEmployees";
            pnlTotalEmployees.Size = new Size(220, 120);
            pnlTotalEmployees.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(167, 189, 181);
            label2.Location = new Point(15, 85);
            label2.Name = "label2";
            label2.Size = new Size(127, 15);
            label2.TabIndex = 6;
            label2.Text = "Across all departments";
            // 
            // lblEmployeeCount
            // 
            lblEmployeeCount.AutoSize = true;
            lblEmployeeCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeCount.ForeColor = Color.White;
            lblEmployeeCount.Location = new Point(15, 40);
            lblEmployeeCount.Name = "lblEmployeeCount";
            lblEmployeeCount.Size = new Size(74, 45);
            lblEmployeeCount.TabIndex = 5;
            lblEmployeeCount.Text = "150";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(167, 189, 181);
            label4.Location = new Point(15, 15);
            label4.Name = "label4";
            label4.Size = new Size(111, 15);
            label4.TabIndex = 4;
            label4.Text = "TOTAL EMPLOYEES";
            // 
            // pnlActiveDepartments
            // 
            pnlActiveDepartments.BackColor = Color.FromArgb(23, 42, 39);
            pnlActiveDepartments.Controls.Add(label5);
            pnlActiveDepartments.Controls.Add(lblActiveCount);
            pnlActiveDepartments.Controls.Add(label7);
            pnlActiveDepartments.Location = new Point(743, 115);
            pnlActiveDepartments.Name = "pnlActiveDepartments";
            pnlActiveDepartments.Size = new Size(220, 120);
            pnlActiveDepartments.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(167, 189, 181);
            label5.Location = new Point(15, 85);
            label5.Name = "label5";
            label5.Size = new Size(90, 15);
            label5.TabIndex = 6;
            label5.Text = "Currently active";
            // 
            // lblActiveCount
            // 
            lblActiveCount.AutoSize = true;
            lblActiveCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveCount.ForeColor = Color.FromArgb(52, 211, 153);
            lblActiveCount.Location = new Point(15, 40);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(56, 45);
            lblActiveCount.TabIndex = 5;
            lblActiveCount.Text = "08";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(167, 189, 181);
            label7.Location = new Point(15, 15);
            label7.Name = "label7";
            label7.Size = new Size(134, 15);
            label7.TabIndex = 4;
            label7.Text = "ACTIVE DEPARTMENTS";
            // 
            // pnlInactiveDepartments
            // 
            pnlInactiveDepartments.BackColor = Color.FromArgb(23, 42, 39);
            pnlInactiveDepartments.Controls.Add(label8);
            pnlInactiveDepartments.Controls.Add(lblInactiveCount);
            pnlInactiveDepartments.Controls.Add(label10);
            pnlInactiveDepartments.Location = new Point(1070, 115);
            pnlInactiveDepartments.Name = "pnlInactiveDepartments";
            pnlInactiveDepartments.Size = new Size(220, 120);
            pnlInactiveDepartments.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(167, 189, 181);
            label8.Location = new Point(15, 85);
            label8.Name = "label8";
            label8.Size = new Size(100, 15);
            label8.TabIndex = 6;
            label8.Text = "Currently inactive";
            // 
            // lblInactiveCount
            // 
            lblInactiveCount.AutoSize = true;
            lblInactiveCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInactiveCount.ForeColor = Color.FromArgb(248, 113, 113);
            lblInactiveCount.Location = new Point(15, 40);
            lblInactiveCount.Name = "lblInactiveCount";
            lblInactiveCount.Size = new Size(56, 45);
            lblInactiveCount.TabIndex = 5;
            lblInactiveCount.Text = "00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(167, 189, 181);
            label10.Location = new Point(15, 15);
            label10.Name = "label10";
            label10.Size = new Size(147, 15);
            label10.TabIndex = 4;
            label10.Text = "INACTIVE DEPARTMENTS";
            // 
            // pnlDepartmentList
            // 
            pnlDepartmentList.Controls.Add(dgvDepartments);
            pnlDepartmentList.Controls.Add(label3);
            pnlDepartmentList.Controls.Add(lblDepartmentListTitle);
            pnlDepartmentList.Location = new Point(98, 258);
            pnlDepartmentList.Name = "pnlDepartmentList";
            pnlDepartmentList.Size = new Size(1206, 400);
            pnlDepartmentList.TabIndex = 10;
            // 
            // dgvDepartments
            // 
            dgvDepartments.AllowUserToAddRows = false;
            dgvDepartments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dgvDepartments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartments.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvDepartments.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvDepartments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvDepartments.ColumnHeadersHeight = 45;
            dgvDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDepartments.Columns.AddRange(new DataGridViewColumn[] { colDepartmentID, colDepartmentName, colStatus, colDepartmentHead, colEmployees });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvDepartments.DefaultCellStyle = dataGridViewCellStyle6;
            dgvDepartments.EnableHeadersVisualStyles = false;
            dgvDepartments.GridColor = Color.FromArgb(41, 65, 59);
            dgvDepartments.Location = new Point(20, 85);
            dgvDepartments.Name = "dgvDepartments";
            dgvDepartments.ReadOnly = true;
            dgvDepartments.RowHeadersVisible = false;
            dgvDepartments.RowTemplate.Height = 40;
            dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepartments.Size = new Size(900, 290);
            dgvDepartments.TabIndex = 12;
            // 
            // colDepartmentID
            // 
            colDepartmentID.HeaderText = "Department ID";
            colDepartmentID.Name = "colDepartmentID";
            colDepartmentID.ReadOnly = true;
            // 
            // colDepartmentName
            // 
            colDepartmentName.HeaderText = "Department Name";
            colDepartmentName.Name = "colDepartmentName";
            colDepartmentName.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colDepartmentHead
            // 
            colDepartmentHead.HeaderText = "Department Head";
            colDepartmentHead.Name = "colDepartmentHead";
            colDepartmentHead.ReadOnly = true;
            // 
            // colEmployees
            // 
            colEmployees.HeaderText = "Employees";
            colEmployees.Name = "colEmployees";
            colEmployees.ReadOnly = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(167, 189, 181);
            label3.Location = new Point(20, 45);
            label3.Name = "label3";
            label3.Size = new Size(239, 15);
            label3.TabIndex = 11;
            label3.Text = "View and manage all company departments";
            // 
            // lblDepartmentListTitle
            // 
            lblDepartmentListTitle.AutoSize = true;
            lblDepartmentListTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepartmentListTitle.ForeColor = Color.White;
            lblDepartmentListTitle.Location = new Point(20, 15);
            lblDepartmentListTitle.Name = "lblDepartmentListTitle";
            lblDepartmentListTitle.Size = new Size(155, 25);
            lblDepartmentListTitle.TabIndex = 0;
            lblDepartmentListTitle.Text = "Department List";
            // 
            // DepartmentControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(13, 27, 25);
            Controls.Add(pnlDepartmentList);
            Controls.Add(pnlInactiveDepartments);
            Controls.Add(pnlActiveDepartments);
            Controls.Add(pnlTotalEmployees);
            Controls.Add(pnlTotalDepartments);
            Controls.Add(btnAddDepartment);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Cursor = Cursors.No;
            Name = "DepartmentControl";
            Size = new Size(1586, 748);
            pnlTotalDepartments.ResumeLayout(false);
            pnlTotalDepartments.PerformLayout();
            pnlTotalEmployees.ResumeLayout(false);
            pnlTotalEmployees.PerformLayout();
            pnlActiveDepartments.ResumeLayout(false);
            pnlActiveDepartments.PerformLayout();
            pnlInactiveDepartments.ResumeLayout(false);
            pnlInactiveDepartments.PerformLayout();
            pnlDepartmentList.ResumeLayout(false);
            pnlDepartmentList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAddDepartment;
        private Panel pnlTotalDepartments;
        private Label lblTotalCount;
        private Label lblTotalTitle;
        private Label lblTotalDescription;
        private Panel pnlTotalEmployees;
        private Label label2;
        private Label lblEmployeeCount;
        private Label label4;
        private Panel pnlActiveDepartments;
        private Label label5;
        private Label lblActiveCount;
        private Label label7;
        private Panel pnlInactiveDepartments;
        private Label label8;
        private Label lblInactiveCount;
        private Label label10;
        private Panel pnlDepartmentList;
        private Label lblDepartmentListTitle;
        private DataGridView dgvDepartments;
        private Label label3;
        private DataGridViewTextBoxColumn colDepartmentID;
        private DataGridViewTextBoxColumn colDepartmentName;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colDepartmentHead;
        private DataGridViewTextBoxColumn colEmployees;
    }
}
