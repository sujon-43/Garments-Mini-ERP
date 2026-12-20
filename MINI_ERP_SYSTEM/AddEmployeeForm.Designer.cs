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
            txtname = new TextBox();
            lblEmpNameError = new Label();
            lblEmpIDError = new Label();
            lblEmailError = new Label();
            lblPhoneError = new Label();
            lblGenderError = new Label();
            lblDepartmentError = new Label();
            lblSalaryError = new Label();
            lblDesignationError = new Label();
            lblStatusError = new Label();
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
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(896, 120);
            pnlHeader.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.FromArgb(36, 214, 195);
            lblFormTitle.Location = new Point(34, 33);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(364, 46);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "+ Add New Employee";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.LightSeaGreen;
            label1.Location = new Point(47, 83);
            label1.Name = "label1";
            label1.Size = new Size(181, 20);
            label1.TabIndex = 1;
            label1.Text = "EMPLOYEE INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.White;
            label2.Location = new Point(47, 289);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 1;
            label2.Text = "Employee ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(47, 176);
            label3.Name = "label3";
            label3.Size = new Size(119, 20);
            label3.TabIndex = 2;
            label3.Text = "Employee Name";
            // 
            // txtEmpID
            // 
            txtEmpID.BackColor = Color.FromArgb(36, 59, 64);
            txtEmpID.BorderStyle = BorderStyle.FixedSingle;
            txtEmpID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmpID.ForeColor = Color.White;
            txtEmpID.Location = new Point(47, 340);
            txtEmpID.Margin = new Padding(3, 4, 3, 4);
            txtEmpID.Name = "txtEmpID";
            txtEmpID.Size = new Size(363, 29);
            txtEmpID.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(47, 404);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 5;
            label4.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(36, 59, 64);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(47, 448);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(363, 29);
            txtEmail.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(47, 521);
            label5.Name = "label5";
            label5.Size = new Size(108, 20);
            label5.TabIndex = 7;
            label5.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(36, 59, 64);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.White;
            txtPhone.Location = new Point(47, 580);
            txtPhone.Margin = new Padding(3, 4, 3, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(363, 29);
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
            cmbGender.Location = new Point(47, 673);
            cmbGender.Margin = new Padding(3, 4, 3, 4);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(154, 29);
            cmbGender.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(47, 631);
            label6.Name = "label6";
            label6.Size = new Size(57, 20);
            label6.TabIndex = 10;
            label6.Text = "Gender";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(480, 631);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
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
            cmbDepartment.Location = new Point(485, 673);
            cmbDepartment.Margin = new Padding(3, 4, 3, 4);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(226, 29);
            cmbDepartment.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(493, 176);
            label8.Name = "label8";
            label8.Size = new Size(92, 20);
            label8.TabIndex = 13;
            label8.Text = "Joining Date";
            // 
            // dtpJoiningDate
            // 
            dtpJoiningDate.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpJoiningDate.CalendarForeColor = Color.FromArgb(36, 59, 64);
            dtpJoiningDate.CalendarMonthBackground = Color.FromArgb(36, 59, 64);
            dtpJoiningDate.Format = DateTimePickerFormat.Short;
            dtpJoiningDate.Location = new Point(493, 220);
            dtpJoiningDate.Margin = new Padding(3, 4, 3, 4);
            dtpJoiningDate.Name = "dtpJoiningDate";
            dtpJoiningDate.Size = new Size(228, 27);
            dtpJoiningDate.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(493, 289);
            label9.Name = "label9";
            label9.Size = new Size(49, 20);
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
            numSalary.Location = new Point(493, 340);
            numSalary.Margin = new Padding(3, 4, 3, 4);
            numSalary.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numSalary.Name = "numSalary";
            numSalary.Size = new Size(175, 27);
            numSalary.TabIndex = 16;
            numSalary.TextAlign = HorizontalAlignment.Right;
            numSalary.ThousandsSeparator = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(493, 404);
            label10.Name = "label10";
            label10.Size = new Size(89, 20);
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
            cmbDesignation.Location = new Point(493, 448);
            cmbDesignation.Margin = new Padding(3, 4, 3, 4);
            cmbDesignation.Name = "cmbDesignation";
            cmbDesignation.Size = new Size(218, 29);
            cmbDesignation.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.ForeColor = Color.White;
            label11.Location = new Point(493, 521);
            label11.Name = "label11";
            label11.Size = new Size(119, 20);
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
            cmbStatus.Location = new Point(493, 569);
            cmbStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(174, 29);
            cmbStatus.TabIndex = 20;
            // 
            // pnlButtonArea
            // 
            pnlButtonArea.Controls.Add(btnCancel);
            pnlButtonArea.Controls.Add(btnSave);
            pnlButtonArea.Location = new Point(34, 777);
            pnlButtonArea.Margin = new Padding(3, 4, 3, 4);
            pnlButtonArea.Name = "pnlButtonArea";
            pnlButtonArea.Size = new Size(807, 143);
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
            btnCancel.Location = new Point(127, 44);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(189, 60);
            btnCancel.TabIndex = 23;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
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
            btnSave.Location = new Point(419, 44);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(189, 60);
            btnSave.TabIndex = 22;
            btnSave.Text = "💾 Save Employee";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtname
            // 
            txtname.BackColor = Color.FromArgb(36, 59, 64);
            txtname.BorderStyle = BorderStyle.FixedSingle;
            txtname.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtname.ForeColor = Color.White;
            txtname.Location = new Point(47, 222);
            txtname.Margin = new Padding(3, 4, 3, 4);
            txtname.Name = "txtname";
            txtname.Size = new Size(363, 29);
            txtname.TabIndex = 22;
            txtname.TextChanged += txtname_TextChanged;
            // 
            // lblEmpNameError
            // 
            lblEmpNameError.BackColor = Color.Transparent;
            lblEmpNameError.ForeColor = Color.FromArgb(255, 107, 107);
            lblEmpNameError.Location = new Point(47, 255);
            lblEmpNameError.Name = "lblEmpNameError";
            lblEmpNameError.Size = new Size(203, 19);
            lblEmpNameError.TabIndex = 23;
            // 
            // lblEmpIDError
            // 
            lblEmpIDError.BackColor = Color.Transparent;
            lblEmpIDError.ForeColor = Color.FromArgb(255, 107, 107);
            lblEmpIDError.Location = new Point(47, 373);
            lblEmpIDError.Name = "lblEmpIDError";
            lblEmpIDError.Size = new Size(203, 19);
            lblEmpIDError.TabIndex = 24;
            // 
            // lblEmailError
            // 
            lblEmailError.BackColor = Color.Transparent;
            lblEmailError.ForeColor = Color.FromArgb(255, 107, 107);
            lblEmailError.Location = new Point(47, 481);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(203, 19);
            lblEmailError.TabIndex = 25;
            // 
            // lblPhoneError
            // 
            lblPhoneError.BackColor = Color.Transparent;
            lblPhoneError.ForeColor = Color.FromArgb(255, 107, 107);
            lblPhoneError.Location = new Point(47, 612);
            lblPhoneError.Name = "lblPhoneError";
            lblPhoneError.Size = new Size(203, 19);
            lblPhoneError.TabIndex = 26;
            // 
            // lblGenderError
            // 
            lblGenderError.BackColor = Color.Transparent;
            lblGenderError.ForeColor = Color.FromArgb(255, 107, 107);
            lblGenderError.Location = new Point(47, 706);
            lblGenderError.Name = "lblGenderError";
            lblGenderError.Size = new Size(203, 19);
            lblGenderError.TabIndex = 27;
            // 
            // lblDepartmentError
            // 
            lblDepartmentError.BackColor = Color.Transparent;
            lblDepartmentError.ForeColor = Color.FromArgb(255, 107, 107);
            lblDepartmentError.Location = new Point(485, 706);
            lblDepartmentError.Name = "lblDepartmentError";
            lblDepartmentError.Size = new Size(203, 19);
            lblDepartmentError.TabIndex = 28;
            // 
            // lblSalaryError
            // 
            lblSalaryError.BackColor = Color.Transparent;
            lblSalaryError.ForeColor = Color.FromArgb(255, 107, 107);
            lblSalaryError.Location = new Point(493, 373);
            lblSalaryError.Name = "lblSalaryError";
            lblSalaryError.Size = new Size(203, 19);
            lblSalaryError.TabIndex = 29;
            // 
            // lblDesignationError
            // 
            lblDesignationError.BackColor = Color.Transparent;
            lblDesignationError.ForeColor = Color.FromArgb(255, 107, 107);
            lblDesignationError.Location = new Point(493, 481);
            lblDesignationError.Name = "lblDesignationError";
            lblDesignationError.Size = new Size(203, 19);
            lblDesignationError.TabIndex = 30;
            // 
            // lblStatusError
            // 
            lblStatusError.BackColor = Color.Transparent;
            lblStatusError.ForeColor = Color.FromArgb(255, 107, 107);
            lblStatusError.Location = new Point(493, 602);
            lblStatusError.Name = "lblStatusError";
            lblStatusError.Size = new Size(203, 19);
            lblStatusError.TabIndex = 31;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 45, 41);
            ClientSize = new Size(896, 961);
            Controls.Add(lblStatusError);
            Controls.Add(lblDesignationError);
            Controls.Add(lblSalaryError);
            Controls.Add(lblDepartmentError);
            Controls.Add(lblGenderError);
            Controls.Add(lblPhoneError);
            Controls.Add(lblEmailError);
            Controls.Add(lblEmpIDError);
            Controls.Add(lblEmpNameError);
            Controls.Add(txtname);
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
            Controls.Add(txtEmpID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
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
        //private TextBox txtEmpID;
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
        private TextBox txtname;
        private Label lblEmpNameError;
        private Label lblEmpIDError;
        private Label lblEmailError;
        private Label lblPhoneError;
        private Label lblGenderError;
        private Label lblDepartmentError;
        private Label lblSalaryError;
        private Label lblDesignationError;
        private Label lblStatusError;
    }
}