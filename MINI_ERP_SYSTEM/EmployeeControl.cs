using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MINI_ERP_SYSTEM
{
    public partial class EmployeeControl : UserControl
    {
        public EmployeeControl()
        {
            InitializeComponent();
            LoadEmployees();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(16, 25, 24);
        }
        private void LoadEmployees()
        {
            SqlConnection conn = new SqlConnection(
                @"Data Source=192.168.0.191,1433;
        Initial Catalog=GarmentsERP;
        User ID=erpuser;
        Password=1234;
        TrustServerCertificate=True;");

            conn.Open();

            
            string totalQuery = "SELECT COUNT(*) FROM Employees";
            SqlCommand totalCmd = new SqlCommand(totalQuery, conn);
            lbltotal.Text = totalCmd.ExecuteScalar().ToString();

            
            string activeQuery = "SELECT COUNT(*) FROM Employees WHERE Status = 'Active'";
            SqlCommand activeCmd = new SqlCommand(activeQuery, conn);
            lblActiveCount.Text = activeCmd.ExecuteScalar().ToString();

            
            string inactiveQuery = "SELECT COUNT(*) FROM Employees WHERE Status = 'Inactive'";
            SqlCommand inactiveCmd = new SqlCommand(inactiveQuery, conn);
            lblInactiveInfo.Text = inactiveCmd.ExecuteScalar().ToString();

            
            string query = @"SELECT E.EmployeeID, E.EmployeeName, E.Email, E.Phone,
                     E.Gender, D.DepartmentName AS Department, E.JoiningDate,
                     E.Salary, E.Designation, E.Status
                     FROM Employees E
                     LEFT JOIN Departments D
                     ON E.DepartmentID = D.DepartmentID";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            dgvEmployees.Rows.Clear();

            while (reader.Read())
            {
                dgvEmployees.Rows.Add(
                    reader["EmployeeID"],
                    reader["EmployeeName"],
                    reader["Department"],
                    reader["Phone"],
                    reader["Status"],
                    reader["Designation"]
                );
            }

            reader.Close();
            conn.Close();
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlEmployeeHeader = new Panel();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            pnlEmployeeCards = new Panel();
            pnlInactiveEmployees = new Panel();
            lblInactiveInfo = new Label();
            panel3 = new Panel();
            label6 = new Label();
            label7 = new Label();
            pnlActiveEmployees = new Panel();
            lblActiveCount = new Label();
            panel1 = new Panel();
            label5 = new Label();
            lblActiveTitle = new Label();
            pnlTotalEmployees = new Panel();
            lbltotal = new Label();
            panel2 = new Panel();
            label3 = new Label();
            label4 = new Label();
            pnlEmployeeToolbar = new Panel();
            btnAddEmployee = new Button();
            txtSearch = new TextBox();
            pnlEmployeeList = new Panel();
            dgvEmployees = new DataGridView();
            colEmpID = new DataGridViewTextBoxColumn();
            colEmpName = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colDesignation = new DataGridViewTextBoxColumn();
            lblDirectoryTitle = new Label();
            pnlEmployeeHeader.SuspendLayout();
            pnlEmployeeCards.SuspendLayout();
            pnlInactiveEmployees.SuspendLayout();
            panel3.SuspendLayout();
            pnlActiveEmployees.SuspendLayout();
            panel1.SuspendLayout();
            pnlTotalEmployees.SuspendLayout();
            panel2.SuspendLayout();
            pnlEmployeeToolbar.SuspendLayout();
            pnlEmployeeList.SuspendLayout();
            ((ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // pnlEmployeeHeader
            // 
            pnlEmployeeHeader.BackColor = Color.FromArgb(11, 32, 34);
            pnlEmployeeHeader.Controls.Add(lblEmployeeSubtitle);
            pnlEmployeeHeader.Controls.Add(lblEmployeeTitle);
            pnlEmployeeHeader.Location = new Point(96, 3);
            pnlEmployeeHeader.Name = "pnlEmployeeHeader";
            pnlEmployeeHeader.Size = new Size(1895, 118);
            pnlEmployeeHeader.TabIndex = 0;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(36, 73);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(347, 20);
            lblEmployeeSubtitle.TabIndex = 1;
            lblEmployeeSubtitle.Text = "Manage your workforce and employee information";
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(25, 26);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(396, 46);
            lblEmployeeTitle.TabIndex = 1;
            lblEmployeeTitle.Text = "\tEmployee Management";
            // 
            // pnlEmployeeCards
            // 
            pnlEmployeeCards.BackColor = Color.FromArgb(16, 25, 24);
            pnlEmployeeCards.Controls.Add(pnlInactiveEmployees);
            pnlEmployeeCards.Controls.Add(pnlActiveEmployees);
            pnlEmployeeCards.Controls.Add(pnlTotalEmployees);
            pnlEmployeeCards.Location = new Point(96, 162);
            pnlEmployeeCards.Name = "pnlEmployeeCards";
            pnlEmployeeCards.Size = new Size(1895, 149);
            pnlEmployeeCards.TabIndex = 1;
            // 
            // pnlInactiveEmployees
            // 
            pnlInactiveEmployees.BackColor = Color.FromArgb(16, 59, 54);
            pnlInactiveEmployees.Controls.Add(lblInactiveInfo);
            pnlInactiveEmployees.Controls.Add(panel3);
            pnlInactiveEmployees.Controls.Add(label7);
            pnlInactiveEmployees.Location = new Point(900, 14);
            pnlInactiveEmployees.Name = "pnlInactiveEmployees";
            pnlInactiveEmployees.Size = new Size(313, 120);
            pnlInactiveEmployees.TabIndex = 3;
            // 
            // lblInactiveInfo
            // 
            lblInactiveInfo.AutoSize = true;
            lblInactiveInfo.BackColor = Color.Transparent;
            lblInactiveInfo.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInactiveInfo.ForeColor = SystemColors.ButtonHighlight;
            lblInactiveInfo.Location = new Point(130, 52);
            lblInactiveInfo.Name = "lblInactiveInfo";
            lblInactiveInfo.Size = new Size(46, 54);
            lblInactiveInfo.TabIndex = 11;
            lblInactiveInfo.Text = "0";
            lblInactiveInfo.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(8, 127, 112);
            panel3.Controls.Add(label6);
            panel3.Location = new Point(29, 23);
            panel3.Name = "panel3";
            panel3.Size = new Size(55, 55);
            panel3.TabIndex = 10;
            // 
            // label6
            // 
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Firebrick;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(55, 55);
            label6.TabIndex = 0;
            label6.Text = "\U0001f7e2";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(184, 209, 206);
            label7.Location = new Point(112, 23);
            label7.Name = "label7";
            label7.Size = new Size(198, 25);
            label7.TabIndex = 12;
            label7.Text = "INACTIVE EMPLOYEES";
            // 
            // pnlActiveEmployees
            // 
            pnlActiveEmployees.BackColor = Color.FromArgb(16, 59, 54);
            pnlActiveEmployees.Controls.Add(lblActiveCount);
            pnlActiveEmployees.Controls.Add(panel1);
            pnlActiveEmployees.Controls.Add(lblActiveTitle);
            pnlActiveEmployees.Location = new Point(433, 14);
            pnlActiveEmployees.Name = "pnlActiveEmployees";
            pnlActiveEmployees.Size = new Size(329, 120);
            pnlActiveEmployees.TabIndex = 3;
            // 
            // lblActiveCount
            // 
            lblActiveCount.AutoSize = true;
            lblActiveCount.BackColor = Color.Transparent;
            lblActiveCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveCount.ForeColor = SystemColors.ButtonHighlight;
            lblActiveCount.Location = new Point(142, 52);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(46, 54);
            lblActiveCount.TabIndex = 8;
            lblActiveCount.Text = "0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(8, 127, 112);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(41, 23);
            panel1.Name = "panel1";
            panel1.Size = new Size(55, 55);
            panel1.TabIndex = 7;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(0, 192, 0);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(55, 55);
            label5.TabIndex = 0;
            label5.Text = "\U0001f7e2";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActiveTitle
            // 
            lblActiveTitle.AutoSize = true;
            lblActiveTitle.BackColor = Color.Transparent;
            lblActiveTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblActiveTitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblActiveTitle.Location = new Point(124, 23);
            lblActiveTitle.Name = "lblActiveTitle";
            lblActiveTitle.Size = new Size(179, 25);
            lblActiveTitle.TabIndex = 9;
            lblActiveTitle.Text = "\tACTIVE EMPLOYEES";
            // 
            // pnlTotalEmployees
            // 
            pnlTotalEmployees.BackColor = Color.FromArgb(16, 59, 54);
            pnlTotalEmployees.Controls.Add(lbltotal);
            pnlTotalEmployees.Controls.Add(panel2);
            pnlTotalEmployees.Controls.Add(label4);
            pnlTotalEmployees.Location = new Point(3, 14);
            pnlTotalEmployees.Name = "pnlTotalEmployees";
            pnlTotalEmployees.Size = new Size(305, 120);
            pnlTotalEmployees.TabIndex = 2;
            // 
            // lbltotal
            // 
            lbltotal.AutoSize = true;
            lbltotal.BackColor = Color.Transparent;
            lbltotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltotal.ForeColor = SystemColors.ButtonHighlight;
            lbltotal.Location = new Point(142, 52);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(92, 54);
            lbltotal.TabIndex = 5;
            lbltotal.Text = "248";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(8, 127, 112);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(41, 23);
            panel2.Name = "panel2";
            panel2.Size = new Size(55, 55);
            panel2.TabIndex = 4;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(184, 209, 206);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(55, 55);
            label3.TabIndex = 0;
            label3.Text = "👥";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(184, 209, 206);
            label4.Location = new Point(122, 23);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 6;
            label4.Text = "Total Employees";
            // 
            // pnlEmployeeToolbar
            // 
            pnlEmployeeToolbar.BackColor = Color.FromArgb(16, 37, 40);
            pnlEmployeeToolbar.Controls.Add(btnAddEmployee);
            pnlEmployeeToolbar.Controls.Add(txtSearch);
            pnlEmployeeToolbar.Location = new Point(96, 348);
            pnlEmployeeToolbar.Name = "pnlEmployeeToolbar";
            pnlEmployeeToolbar.Size = new Size(1210, 65);
            pnlEmployeeToolbar.TabIndex = 2;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.BackColor = Color.FromArgb(23, 98, 78);
            btnAddEmployee.Cursor = Cursors.Hand;
            btnAddEmployee.FlatAppearance.BorderSize = 0;
            btnAddEmployee.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnAddEmployee.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnAddEmployee.FlatStyle = FlatStyle.Flat;
            btnAddEmployee.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.Location = new Point(1030, 14);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(175, 40);
            btnAddEmployee.TabIndex = 1;
            btnAddEmployee.Text = "+ Add Employee";
            btnAddEmployee.UseVisualStyleBackColor = false;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(36, 59, 64);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(22, 19);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by name or ID...";
            txtSearch.Size = new Size(920, 32);
            txtSearch.TabIndex = 0;
            // 
            // pnlEmployeeList
            // 
            pnlEmployeeList.BackColor = Color.FromArgb(16, 37, 40);
            pnlEmployeeList.Controls.Add(dgvEmployees);
            pnlEmployeeList.Controls.Add(lblDirectoryTitle);
            pnlEmployeeList.Location = new Point(96, 419);
            pnlEmployeeList.Name = "pnlEmployeeList";
            pnlEmployeeList.Size = new Size(1210, 400);
            pnlEmployeeList.TabIndex = 3;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.BackgroundColor = Color.FromArgb(16, 37, 40);
            dgvEmployees.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 98, 78);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { colEmpID, colEmpName, colDepartment, colPhone, colStatus, colDesignation });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(16, 37, 40);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(23, 98, 78);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvEmployees.DefaultCellStyle = dataGridViewCellStyle4;
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.GridColor = Color.FromArgb(49, 80, 75);
            dgvEmployees.Location = new Point(0, 58);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.RowHeadersWidth = 51;
            dgvEmployees.RowTemplate.Height = 42;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(1210, 310);
            dgvEmployees.TabIndex = 1;
            // 
            // colEmpID
            // 
            colEmpID.HeaderText = "Employee ID";
            colEmpID.MinimumWidth = 6;
            colEmpID.Name = "colEmpID";
            // 
            // colEmpName
            // 
            colEmpName.HeaderText = "Employee Name";
            colEmpName.MinimumWidth = 6;
            colEmpName.Name = "colEmpName";
            // 
            // colDepartment
            // 
            colDepartment.HeaderText = "Department";
            colDepartment.MinimumWidth = 6;
            colDepartment.Name = "colDepartment";
            // 
            // colPhone
            // 
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            // 
            // colDesignation
            // 
            colDesignation.HeaderText = "Designation";
            colDesignation.MinimumWidth = 6;
            colDesignation.Name = "colDesignation";
            // 
            // lblDirectoryTitle
            // 
            lblDirectoryTitle.AutoSize = true;
            lblDirectoryTitle.BackColor = Color.Transparent;
            lblDirectoryTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDirectoryTitle.ForeColor = Color.White;
            lblDirectoryTitle.Location = new Point(20, 18);
            lblDirectoryTitle.Name = "lblDirectoryTitle";
            lblDirectoryTitle.Size = new Size(317, 37);
            lblDirectoryTitle.TabIndex = 0;
            lblDirectoryTitle.Text = "👥 Employee Directory";
            // 
            // EmployeeControl
            // 
            AutoScroll = true;
            BackColor = Color.FromArgb(13, 27, 25);
            Controls.Add(pnlEmployeeList);
            Controls.Add(pnlEmployeeToolbar);
            Controls.Add(pnlEmployeeCards);
            Controls.Add(pnlEmployeeHeader);
            Name = "EmployeeControl";
            Size = new Size(1581, 722);
            pnlEmployeeHeader.ResumeLayout(false);
            pnlEmployeeHeader.PerformLayout();
            pnlEmployeeCards.ResumeLayout(false);
            pnlInactiveEmployees.ResumeLayout(false);
            pnlInactiveEmployees.PerformLayout();
            panel3.ResumeLayout(false);
            pnlActiveEmployees.ResumeLayout(false);
            pnlActiveEmployees.PerformLayout();
            panel1.ResumeLayout(false);
            pnlTotalEmployees.ResumeLayout(false);
            pnlTotalEmployees.PerformLayout();
            panel2.ResumeLayout(false);
            pnlEmployeeToolbar.ResumeLayout(false);
            pnlEmployeeToolbar.PerformLayout();
            pnlEmployeeList.ResumeLayout(false);
            pnlEmployeeList.PerformLayout();
            ((ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm addForm = new AddEmployeeForm();
            addForm.ShowDialog();
            LoadEmployees();
        }
    }
}
