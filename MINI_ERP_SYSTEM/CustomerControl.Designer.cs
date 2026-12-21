namespace MINI_ERP_SYSTEM
{
    partial class CustomerControl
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
            btnAdd = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tlpcard = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblNewCount = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblActive = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblTotal = new Label();
            label4 = new Label();
            pnlForm = new Panel();
            label11 = new Label();
            txtAddress = new TextBox();
            txtCountry = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtCompany = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtName = new TextBox();
            label10 = new Label();
            dgvCustomers = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            ColCompany = new DataGridViewTextBoxColumn();
            Colphone = new DataGridViewTextBoxColumn();
            ColCountry = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblEmpNameError = new Label();
            labeCompanyerror = new Label();
            lblphoneerror = new Label();
            lblerror = new Label();
            lblcountry = new Label();
            lbladress = new Label();
            pnlHeader.SuspendLayout();
            tlpcard.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnAdd);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 89);
            pnlHeader.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(24, 54);
            label1.Name = "label1";
            label1.Size = new Size(203, 15);
            label1.TabIndex = 5;
            label1.Text = "Manage your buyers and their Details";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(23, 98, 78);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(1016, 27);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(175, 40);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Customer";
            btnAdd.UseVisualStyleBackColor = false;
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
            lblEmployeeTitle.Size = new Size(287, 40);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Customer Directory";
            lblEmployeeTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpcard
            // 
            tlpcard.BackColor = Color.FromArgb(13, 31, 38);
            tlpcard.CausesValidation = false;
            tlpcard.ColumnCount = 3;
            tlpcard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpcard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpcard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpcard.Controls.Add(pnlCard3, 2, 0);
            tlpcard.Controls.Add(pnlCard2, 1, 0);
            tlpcard.Controls.Add(pnlCard1, 0, 0);
            tlpcard.Dock = DockStyle.Top;
            tlpcard.Location = new Point(0, 89);
            tlpcard.Name = "tlpcard";
            tlpcard.RowCount = 1;
            tlpcard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpcard.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpcard.Size = new Size(1200, 132);
            tlpcard.TabIndex = 6;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblNewCount);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(800, 8);
            pnlCard3.Margin = new Padding(0, 8, 8, 8);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(392, 116);
            pnlCard3.TabIndex = 4;
            // 
            // lblNewCount
            // 
            lblNewCount.AutoSize = true;
            lblNewCount.BackColor = Color.Transparent;
            lblNewCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewCount.ForeColor = SystemColors.ButtonHighlight;
            lblNewCount.Location = new Point(154, 47);
            lblNewCount.Name = "lblNewCount";
            lblNewCount.Size = new Size(56, 45);
            lblNewCount.TabIndex = 12;
            lblNewCount.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(119, 16);
            label2.Name = "label2";
            label2.Size = new Size(135, 21);
            label2.TabIndex = 13;
            label2.Text = "New This Month";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblActive);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(400, 8);
            pnlCard2.Margin = new Padding(0, 8, 8, 8);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(392, 116);
            pnlCard2.TabIndex = 3;
            // 
            // lblActive
            // 
            lblActive.AutoSize = true;
            lblActive.BackColor = Color.Transparent;
            lblActive.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActive.ForeColor = SystemColors.ButtonHighlight;
            lblActive.Location = new Point(152, 47);
            lblActive.Name = "lblActive";
            lblActive.Size = new Size(56, 45);
            lblActive.TabIndex = 10;
            lblActive.Text = "00";
            lblActive.Click += lblPaid_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(122, 16);
            label3.Name = "label3";
            label3.Size = new Size(142, 21);
            label3.TabIndex = 11;
            label3.Text = "Active Customers";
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
            pnlCard1.Size = new Size(392, 116);
            pnlCard1.TabIndex = 2;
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
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(112, 16);
            label4.Name = "label4";
            label4.Size = new Size(132, 21);
            label4.TabIndex = 9;
            label4.Text = "Total Customers";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(lbladress);
            pnlForm.Controls.Add(lblcountry);
            pnlForm.Controls.Add(lblerror);
            pnlForm.Controls.Add(lblphoneerror);
            pnlForm.Controls.Add(labeCompanyerror);
            pnlForm.Controls.Add(lblEmpNameError);
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtAddress);
            pnlForm.Controls.Add(txtCountry);
            pnlForm.Controls.Add(txtEmail);
            pnlForm.Controls.Add(txtPhone);
            pnlForm.Controls.Add(txtCompany);
            pnlForm.Controls.Add(label5);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(label9);
            pnlForm.Controls.Add(label7);
            pnlForm.Controls.Add(label6);
            pnlForm.Controls.Add(label8);
            pnlForm.Controls.Add(txtName);
            pnlForm.Controls.Add(label10);
            pnlForm.Dock = DockStyle.Right;
            pnlForm.Location = new Point(800, 221);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(400, 520);
            pnlForm.TabIndex = 7;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(21, 3);
            label11.Name = "label11";
            label11.Size = new Size(140, 25);
            label11.TabIndex = 33;
            label11.Text = "Add Customer";
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.FromArgb(36, 59, 64);
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.White;
            txtAddress.Location = new Point(20, 381);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(318, 25);
            txtAddress.TabIndex = 32;
            // 
            // txtCountry
            // 
            txtCountry.BackColor = Color.FromArgb(36, 59, 64);
            txtCountry.BorderStyle = BorderStyle.FixedSingle;
            txtCountry.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCountry.ForeColor = Color.White;
            txtCountry.Location = new Point(20, 315);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(318, 25);
            txtCountry.TabIndex = 31;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(36, 59, 64);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(21, 245);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(318, 25);
            txtEmail.TabIndex = 29;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(36, 59, 64);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.White;
            txtPhone.Location = new Point(21, 176);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(318, 25);
            txtPhone.TabIndex = 28;
            // 
            // txtCompany
            // 
            txtCompany.BackColor = Color.FromArgb(36, 59, 64);
            txtCompany.BorderStyle = BorderStyle.FixedSingle;
            txtCompany.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCompany.ForeColor = Color.White;
            txtCompany.Location = new Point(21, 116);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(318, 25);
            txtCompany.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(21, 98);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 26;
            label5.Text = "Company";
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
            btnClear.Location = new Point(24, 436);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(109, 41);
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
            btnSave.Location = new Point(216, 436);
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
            label9.Location = new Point(20, 363);
            label9.Name = "label9";
            label9.Size = new Size(49, 15);
            label9.TabIndex = 22;
            label9.Text = "Address";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(20, 297);
            label7.Name = "label7";
            label7.Size = new Size(50, 15);
            label7.TabIndex = 19;
            label7.Text = "Country";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(21, 227);
            label6.Name = "label6";
            label6.Size = new Size(36, 15);
            label6.TabIndex = 17;
            label6.Text = "Email";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(24, 158);
            label8.Name = "label8";
            label8.Size = new Size(41, 15);
            label8.TabIndex = 15;
            label8.Text = "Phone";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(36, 59, 64);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.ForeColor = Color.FromArgb(230, 241, 239);
            txtName.Location = new Point(21, 56);
            txtName.Name = "txtName";
            txtName.Size = new Size(318, 25);
            txtName.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(21, 38);
            label10.Name = "label10";
            label10.Size = new Size(61, 15);
            label10.TabIndex = 5;
            label10.Text = "Full Name";
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvCustomers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvCustomers.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCustomers.ColumnHeadersHeight = 45;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { colName, ColCompany, Colphone, ColCountry, colStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCustomers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.GridColor = Color.FromArgb(41, 65, 59);
            dgvCustomers.Location = new Point(0, 221);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowTemplate.Height = 40;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(800, 520);
            dgvCustomers.TabIndex = 15;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // ColCompany
            // 
            ColCompany.HeaderText = "Company";
            ColCompany.Name = "ColCompany";
            ColCompany.ReadOnly = true;
            // 
            // Colphone
            // 
            Colphone.HeaderText = "Phone";
            Colphone.Name = "Colphone";
            Colphone.ReadOnly = true;
            // 
            // ColCountry
            // 
            ColCountry.HeaderText = "Country";
            ColCountry.Name = "ColCountry";
            ColCountry.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblEmpNameError
            // 
            lblEmpNameError.BackColor = Color.Transparent;
            lblEmpNameError.ForeColor = Color.FromArgb(255, 107, 107);
            lblEmpNameError.Location = new Point(21, 84);
            lblEmpNameError.Name = "lblEmpNameError";
            lblEmpNameError.Size = new Size(178, 14);
            lblEmpNameError.TabIndex = 34;
            // 
            // labeCompanyerror
            // 
            labeCompanyerror.BackColor = Color.Transparent;
            labeCompanyerror.ForeColor = Color.FromArgb(255, 107, 107);
            labeCompanyerror.Location = new Point(21, 144);
            labeCompanyerror.Name = "labeCompanyerror";
            labeCompanyerror.Size = new Size(178, 14);
            labeCompanyerror.TabIndex = 35;
            // 
            // lblphoneerror
            // 
            lblphoneerror.BackColor = Color.Transparent;
            lblphoneerror.ForeColor = Color.FromArgb(255, 107, 107);
            lblphoneerror.Location = new Point(23, 204);
            lblphoneerror.Name = "lblphoneerror";
            lblphoneerror.Size = new Size(178, 14);
            lblphoneerror.TabIndex = 36;
            lblphoneerror.Click += label12_Click;
            // 
            // lblerror
            // 
            lblerror.BackColor = Color.Transparent;
            lblerror.ForeColor = Color.FromArgb(255, 107, 107);
            lblerror.Location = new Point(21, 273);
            lblerror.Name = "lblerror";
            lblerror.Size = new Size(178, 14);
            lblerror.TabIndex = 37;
            // 
            // lblcountry
            // 
            lblcountry.BackColor = Color.Transparent;
            lblcountry.ForeColor = Color.FromArgb(255, 107, 107);
            lblcountry.Location = new Point(20, 343);
            lblcountry.Name = "lblcountry";
            lblcountry.Size = new Size(178, 20);
            lblcountry.TabIndex = 38;
            // 
            // lbladress
            // 
            lbladress.BackColor = Color.Transparent;
            lbladress.ForeColor = Color.FromArgb(255, 107, 107);
            lbladress.Location = new Point(23, 409);
            lbladress.Name = "lbladress";
            lbladress.Size = new Size(178, 14);
            lbladress.TabIndex = 39;
            // 
            // CustomerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 27, 25);
            Controls.Add(dgvCustomers);
            Controls.Add(pnlForm);
            Controls.Add(tlpcard);
            Controls.Add(pnlHeader);
            Name = "CustomerControl";
            Size = new Size(1200, 741);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpcard.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnAdd;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private Label label1;
        private TableLayoutPanel tlpcard;
        private Panel pnlCard1;
        private Label lblTotal;
        private Label label4;
        private Panel pnlCard2;
        private Label lblActive;
        private Label label3;
        private Panel pnlCard3;
        private Label lblNewCount;
        private Label label2;
        private Panel pnlForm;
        private TextBox txtAddress;
        private TextBox txtCountry;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtCompany;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtName;
        private Label label10;
        private Label label11;
        private DataGridView dgvCustomers;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn ColCompany;
        private DataGridViewTextBoxColumn Colphone;
        private DataGridViewTextBoxColumn ColCountry;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblEmpNameError;
        private Label lblphoneerror;
        private Label labeCompanyerror;
        private Label lbladress;
        private Label lblcountry;
        private Label lblerror;
    }
}
