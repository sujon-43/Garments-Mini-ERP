namespace MINI_ERP_SYSTEM
{
    partial class AddEmployeeForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblFormTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtEmpID = new TextBox();
            txtEmpName = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtPhone = new TextBox();
            cmbGender = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            cmbDepartment = new ComboBox();
            label8 = new Label();
            dtpJoiningDate = new DateTimePicker();
            label9 = new Label();
            numSalary = new NumericUpDown();
            label10 = new Label();
            cmbDesignation = new ComboBox();
            label11 = new Label();
            cmbStatus = new ComboBox();
            pnlButtonArea = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
            pnlButtonArea.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(16, 45, 41);
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(784, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.FromArgb(36, 214, 195);
            lblFormTitle.Location = new Point(30, 25);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(294, 37);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "+ Add New Employee";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.LightSeaGreen;
            label1.Location = new Point(41, 62);
            label1.Name = "label1";
            label1.Size = new Size(148, 15);
            label1.TabIndex = 1;
            label1.Text = "EMPLOYEE INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.White;
            label2.Location = new Point(41, 217);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "Employee ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(41, 132);
            label3.Name = "label3";
            label3.Size = new Size(94, 15);
            label3.TabIndex = 2;
            label3.Text = "Employee Name";
            // 
            // txtEmpID
            // 
            txtEmpID.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpID.BorderStyle = BorderStyle.FixedSingle;
            txtEmpID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpID.ForeColor = Color.White;
            txtEmpID.Location = new Point(41, 163);
            txtEmpID.Name = "txtEmpID";
            txtEmpID.ReadOnly = true;
            txtEmpID.Size = new Size(318, 25);
            txtEmpID.TabIndex = 3;
            // 
            // txtEmpName
            // 
            txtEmpName.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpName.BorderStyle = BorderStyle.FixedSingle;
            txtEmpName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpName.ForeColor = Color.White;
            txtEmpName.Location = new Point(41, 255);
            txtEmpName.Name = "txtEmpName";
            txtEmpName.ReadOnly = true;
            txtEmpName.Size = new Size(318, 25);
            txtEmpName.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(41, 303);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 5;
            label4.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(36, 59, 64);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(41, 336);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(318, 25);
            txtEmail.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(41, 391);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 7;
            label5.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(36, 59, 64);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.White;
            txtPhone.Location = new Point(41, 435);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(318, 25);
            txtPhone.TabIndex = 8;
            // 
            // cmbGender
            // 
            cmbGender.BackColor = Color.FromArgb(36, 59, 64);
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FlatStyle = FlatStyle.Flat;
            cmbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGender.ForeColor = Color.White;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(41, 505);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(135, 25);
            cmbGender.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(41, 473);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 10;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(420, 473);
            label7.Name = "label7";
            label7.Size = new Size(70, 15);
            label7.TabIndex = 11;
            label7.Text = "Department";
            // 
            // cmbDepartment
            // 
            cmbDepartment.BackColor = Color.FromArgb(36, 59, 64);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FlatStyle = FlatStyle.Flat;
            cmbDepartment.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDepartment.ForeColor = Color.White;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Items.AddRange(new object[] { "HR", "Production", "Accounts", "Quality control", "Store", "IT", "Admin" });
            cmbDepartment.Location = new Point(424, 505);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(198, 25);
            cmbDepartment.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(431, 132);
            label8.Name = "label8";
            label8.Size = new Size(72, 15);
            label8.TabIndex = 13;
            label8.Text = "Joining Date";
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpJoiningDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpJoiningDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpJoiningDate.Format = DateTimePickerFormat.Short;
            dtpJoiningDate.Location = new Point(431, 165);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.Size = new Size(200, 23);
            dtpJoiningDate.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(431, 217);
            label9.Name = "label9";
            label9.Size = new Size(38, 15);
            label9.TabIndex = 15;
            label9.Text = "Salary";
            // 
            // numSalary
            // 
            numSalary.BackColor = Color.FromArgb(36, 59, 64);
            numSalary.BorderStyle = BorderStyle.FixedSingle;
            numSalary.DecimalPlaces = 2;
            numSalary.ForeColor = SystemColors.Menu;
            numSalary.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            numSalary.Location = new Point(431, 255);
            numSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numSalary.Name = "numSalary";
            numSalary.Size = new Size(153, 23);
            numSalary.TabIndex = 16;
            numSalary.TextAlign = HorizontalAlignment.Right;
            numSalary.ThousandsSeparator = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(431, 303);
            label10.Name = "label10";
            label10.Size = new Size(70, 15);
            label10.TabIndex = 17;
            label10.Text = "Designation";
            // 
            // cmbDesignation
            // 
            cmbDesignation.BackColor = Color.FromArgb(36, 59, 64);
            cmbDesignation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDesignation.FlatStyle = FlatStyle.Flat;
            cmbDesignation.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDesignation.ForeColor = Color.White;
            cmbDesignation.FormattingEnabled = true;
            cmbDesignation.Items.AddRange(new object[] { "Manager", "Executive", "Supervisor", "Operator", "Accountant", "Inspector" });
            cmbDesignation.Location = new Point(431, 336);
            cmbDesignation.Name = "cmbDesignation";
            cmbDesignation.Size = new Size(191, 25);
            cmbDesignation.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.ForeColor = Color.White;
            label11.Location = new Point(431, 391);
            label11.Name = "label11";
            label11.Size = new Size(94, 15);
            label11.TabIndex = 19;
            label11.Text = "Employee Status";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(36, 59, 64);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.Location = new Point(431, 434);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(153, 25);
            cmbStatus.TabIndex = 20;
            // 
            // pnlButtonArea
            // 
            pnlButtonArea.Controls.Add(btnCancel);
            pnlButtonArea.Controls.Add(btnSave);
            pnlButtonArea.Location = new Point(30, 583);
            pnlButtonArea.Name = "pnlButtonArea";
            pnlButtonArea.Size = new Size(706, 107);
            pnlButtonArea.TabIndex = 21;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(52, 71, 70);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(111, 33);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(165, 45);
            btnCancel.TabIndex = 23;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += this.btnCancel_Click;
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
            btnSave.Location = new Point(367, 33);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(165, 45);
            btnSave.TabIndex = 22;
            btnSave.Text = "💾 Save Employee";
            btnSave.UseVisualStyleBackColor = false;
            //btnSave.Click += btnSave_Click;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 45, 41);
            ClientSize = new Size(784, 721);
            Controls.Add(pnlButtonArea);
            Controls.Add(cmbStatus);
            Controls.Add(label11);
            Controls.Add(cmbDesignation);
            Controls.Add(label10);
            Controls.Add(numSalary);
            Controls.Add(label9);
            Controls.Add(dtpJoiningDate);
            Controls.Add(label8);
            Controls.Add(cmbDepartment);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(cmbGender);
            Controls.Add(txtPhone);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(txtEmpName);
            Controls.Add(txtEmpID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEmployeeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Employee";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
            pnlButtonArea.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblFormTitle;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtEmpID;
        private TextBox txtEmpName;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private TextBox txtPhone;
        private ComboBox cmbGender;
        private Label label6;
        private Label label7;
        private ComboBox cmbDepartment;
        private Label label8;
        private DateTimePicker dtpJoiningDate;
        private Label label9;
        private NumericUpDown numSalary;
        private Label label10;
        private ComboBox cmbDesignation;
        private Label label11;
        private ComboBox cmbStatus;
        private Panel pnlButtonArea;
        private Button btnSave;
        private Button btnCancel;
    }
}