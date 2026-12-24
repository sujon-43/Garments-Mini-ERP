namespace MINI_ERP_SYSTEM
{
    partial class SuppliersControl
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
            label1 = new Label();
            btnAddSupplier = new Button();
            lblEmployeeSubtitle = new Label();
            lblEmployeeTitle = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pnlCard3 = new Panel();
            lblActiveSupplier = new Label();
            label2 = new Label();
            pnlCard2 = new Panel();
            lblPending = new Label();
            label3 = new Label();
            pnlCard1 = new Panel();
            lblTotal = new Label();
            label4 = new Label();
            pnlForm = new Panel();
            label11 = new Label();
            txtAddress = new TextBox();
            txtPaymentterm = new TextBox();
            txtMaterial = new TextBox();
            txtPhone = new TextBox();
            txtContact = new TextBox();
            label5 = new Label();
            btnClear = new Button();
            btnSave = new Button();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            txtName = new TextBox();
            label10 = new Label();
            dgvSupplier = new DataGridView();
            colSupplierId = new DataGridViewTextBoxColumn();
            colSupplierName = new DataGridViewTextBoxColumn();
            colContactPerson = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colMaterialType = new DataGridViewTextBoxColumn();
            colPaymentTerms = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSupplier).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 31, 36);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnAddSupplier);
            pnlHeader.Controls.Add(lblEmployeeSubtitle);
            pnlHeader.Controls.Add(lblEmployeeTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1257, 119);
            pnlHeader.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(184, 209, 206);
            label1.Location = new Point(27, 72);
            label1.Name = "label1";
            label1.Size = new Size(256, 20);
            label1.TabIndex = 5;
            label1.Text = "manage fabric and material suppliers";
            // 
            // btnAddSupplier
            // 
            btnAddSupplier.BackColor = Color.FromArgb(23, 98, 78);
            btnAddSupplier.Cursor = Cursors.Hand;
            btnAddSupplier.FlatAppearance.BorderSize = 0;
            btnAddSupplier.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 77, 62);
            btnAddSupplier.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnAddSupplier.FlatStyle = FlatStyle.Flat;
            btnAddSupplier.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddSupplier.ForeColor = Color.White;
            btnAddSupplier.Location = new Point(1034, 39);
            btnAddSupplier.Margin = new Padding(3, 4, 3, 4);
            btnAddSupplier.Name = "btnAddSupplier";
            btnAddSupplier.Size = new Size(200, 53);
            btnAddSupplier.TabIndex = 4;
            btnAddSupplier.Text = "Add Supplier";
            btnAddSupplier.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeSubtitle
            // 
            lblEmployeeSubtitle.AutoSize = true;
            lblEmployeeSubtitle.BackColor = Color.Transparent;
            lblEmployeeSubtitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeSubtitle.Location = new Point(21, 84);
            lblEmployeeSubtitle.Name = "lblEmployeeSubtitle";
            lblEmployeeSubtitle.Size = new Size(0, 20);
            lblEmployeeSubtitle.TabIndex = 2;
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.BackColor = Color.Transparent;
            lblEmployeeTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(53, 217, 208);
            lblEmployeeTitle.Location = new Point(21, 19);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(184, 50);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Suppliers";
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
            tableLayoutPanel1.Location = new Point(0, 119);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 172F));
            tableLayoutPanel1.Size = new Size(1257, 172);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(53, 47, 34);
            pnlCard3.Controls.Add(lblActiveSupplier);
            pnlCard3.Controls.Add(label2);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(838, 11);
            pnlCard3.Margin = new Padding(0, 11, 9, 11);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(410, 150);
            pnlCard3.TabIndex = 5;
            // 
            // lblActiveSupplier
            // 
            lblActiveSupplier.AutoSize = true;
            lblActiveSupplier.BackColor = Color.Transparent;
            lblActiveSupplier.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActiveSupplier.ForeColor = SystemColors.ButtonHighlight;
            lblActiveSupplier.Location = new Point(176, 63);
            lblActiveSupplier.Name = "lblActiveSupplier";
            lblActiveSupplier.Size = new Size(69, 54);
            lblActiveSupplier.TabIndex = 12;
            lblActiveSupplier.Text = "00";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(213, 227, 224);
            label2.Location = new Point(136, 21);
            label2.Name = "label2";
            label2.Size = new Size(163, 28);
            label2.TabIndex = 13;
            label2.Text = "Active suppliers";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(17, 48, 79);
            pnlCard2.Controls.Add(lblPending);
            pnlCard2.Controls.Add(label3);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(419, 11);
            pnlCard2.Margin = new Padding(0, 11, 9, 11);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(410, 150);
            pnlCard2.TabIndex = 4;
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.ForeColor = SystemColors.ButtonHighlight;
            lblPending.Location = new Point(174, 63);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(69, 54);
            lblPending.TabIndex = 10;
            lblPending.Text = "00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(213, 227, 224);
            label3.Location = new Point(139, 21);
            label3.Name = "label3";
            label3.Size = new Size(186, 28);
            label3.TabIndex = 11;
            label3.Text = "Pending Payments";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(19, 64, 55);
            pnlCard1.Controls.Add(lblTotal);
            pnlCard1.Controls.Add(label4);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(0, 11);
            pnlCard1.Margin = new Padding(0, 11, 9, 11);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(410, 150);
            pnlCard1.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.ButtonHighlight;
            lblTotal.Location = new Point(157, 69);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 54);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(213, 227, 224);
            label4.Location = new Point(128, 21);
            label4.Name = "label4";
            label4.Size = new Size(152, 28);
            label4.TabIndex = 9;
            label4.Text = "Total Suppliers";
            // 
            // pnlForm
            // 
            pnlForm.AutoScroll = true;
            pnlForm.Controls.Add(label11);
            pnlForm.Controls.Add(txtAddress);
            pnlForm.Controls.Add(txtPaymentterm);
            pnlForm.Controls.Add(txtMaterial);
            pnlForm.Controls.Add(txtPhone);
            pnlForm.Controls.Add(txtContact);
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
            pnlForm.Location = new Point(800, 291);
            pnlForm.Margin = new Padding(3, 4, 3, 4);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(457, 642);
            pnlForm.TabIndex = 8;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(213, 227, 224);
            label11.Location = new Point(24, 4);
            label11.Name = "label11";
            label11.Size = new Size(163, 32);
            label11.TabIndex = 33;
            label11.Text = "Add Supplier";
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.FromArgb(36, 59, 64);
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.White;
            txtAddress.Location = new Point(24, 460);
            txtAddress.Margin = new Padding(3, 4, 3, 4);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(363, 29);
            txtAddress.TabIndex = 32;
            // 
            // txtPaymentterm
            // 
            txtPaymentterm.BackColor = Color.FromArgb(36, 59, 64);
            txtPaymentterm.BorderStyle = BorderStyle.FixedSingle;
            txtPaymentterm.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaymentterm.ForeColor = Color.White;
            txtPaymentterm.Location = new Point(24, 381);
            txtPaymentterm.Margin = new Padding(3, 4, 3, 4);
            txtPaymentterm.Name = "txtPaymentterm";
            txtPaymentterm.Size = new Size(363, 29);
            txtPaymentterm.TabIndex = 31;
            // 
            // txtMaterial
            // 
            txtMaterial.BackColor = Color.FromArgb(36, 59, 64);
            txtMaterial.BorderStyle = BorderStyle.FixedSingle;
            txtMaterial.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaterial.ForeColor = Color.White;
            txtMaterial.Location = new Point(24, 299);
            txtMaterial.Margin = new Padding(3, 4, 3, 4);
            txtMaterial.Name = "txtMaterial";
            txtMaterial.Size = new Size(363, 29);
            txtMaterial.TabIndex = 29;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(36, 59, 64);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.White;
            txtPhone.Location = new Point(24, 223);
            txtPhone.Margin = new Padding(3, 4, 3, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(363, 29);
            txtPhone.TabIndex = 28;
            // 
            // txtContact
            // 
            txtContact.BackColor = Color.FromArgb(36, 59, 64);
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContact.ForeColor = Color.White;
            txtContact.Location = new Point(24, 149);
            txtContact.Margin = new Padding(3, 4, 3, 4);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(363, 29);
            txtContact.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(24, 125);
            label5.Name = "label5";
            label5.Size = new Size(109, 20);
            label5.TabIndex = 26;
            label5.Text = "Contact person";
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
            btnClear.Location = new Point(198, 525);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 55);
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
            btnSave.Location = new Point(24, 525);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 55);
            btnSave.TabIndex = 24;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.ForeColor = Color.White;
            label9.Location = new Point(22, 436);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 22;
            label9.Text = "Address";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.White;
            label7.Location = new Point(22, 357);
            label7.Name = "label7";
            label7.Size = new Size(106, 20);
            label7.TabIndex = 19;
            label7.Text = "Payment terms";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(24, 275);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 17;
            label6.Text = "Material type";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.White;
            label8.Location = new Point(24, 199);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 15;
            label8.Text = "Phone";
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(36, 59, 64);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.ForeColor = Color.FromArgb(230, 241, 239);
            txtName.Location = new Point(24, 75);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(363, 29);
            txtName.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.ForeColor = Color.White;
            label10.Location = new Point(24, 51);
            label10.Name = "label10";
            label10.Size = new Size(108, 20);
            label10.TabIndex = 5;
            label10.Text = "Supplier Name";
            // 
            // dgvSupplier
            // 
            dgvSupplier.AllowUserToAddRows = false;
            dgvSupplier.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(27, 51, 46);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dgvSupplier.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvSupplier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSupplier.BackgroundColor = Color.FromArgb(23, 42, 39);
            dgvSupplier.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(16, 44, 41);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvSupplier.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvSupplier.ColumnHeadersHeight = 45;
            dgvSupplier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSupplier.Columns.AddRange(new DataGridViewColumn[] { colSupplierId, colSupplierName, colContactPerson, colPhone, colMaterialType, colPaymentTerms });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(23, 42, 39);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(8, 123, 87);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvSupplier.DefaultCellStyle = dataGridViewCellStyle6;
            dgvSupplier.Dock = DockStyle.Fill;
            dgvSupplier.EnableHeadersVisualStyles = false;
            dgvSupplier.GridColor = Color.FromArgb(41, 65, 59);
            dgvSupplier.Location = new Point(0, 291);
            dgvSupplier.Margin = new Padding(3, 4, 3, 4);
            dgvSupplier.Name = "dgvSupplier";
            dgvSupplier.ReadOnly = true;
            dgvSupplier.RowHeadersVisible = false;
            dgvSupplier.RowHeadersWidth = 51;
            dgvSupplier.RowTemplate.Height = 40;
            dgvSupplier.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSupplier.Size = new Size(800, 642);
            dgvSupplier.TabIndex = 16;
            // 
            // colSupplierId
            // 
            colSupplierId.HeaderText = "Id";
            colSupplierId.MinimumWidth = 6;
            colSupplierId.Name = "colSupplierId";
            colSupplierId.ReadOnly = true;
            colSupplierId.Visible = false;
            // 
            // colSupplierName
            // 
            colSupplierName.HeaderText = "Supplier";
            colSupplierName.MinimumWidth = 6;
            colSupplierName.Name = "colSupplierName";
            colSupplierName.ReadOnly = true;
            // 
            // colContactPerson
            // 
            colContactPerson.HeaderText = "Contact person";
            colContactPerson.MinimumWidth = 6;
            colContactPerson.Name = "colContactPerson";
            colContactPerson.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 120F;
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colMaterialType
            // 
            colMaterialType.FillWeight = 80F;
            colMaterialType.HeaderText = "Material";
            colMaterialType.MinimumWidth = 6;
            colMaterialType.Name = "colMaterialType";
            colMaterialType.ReadOnly = true;
            // 
            // colPaymentTerms
            // 
            colPaymentTerms.FillWeight = 70F;
            colPaymentTerms.HeaderText = "Terms";
            colPaymentTerms.MinimumWidth = 6;
            colPaymentTerms.Name = "colPaymentTerms";
            colPaymentTerms.ReadOnly = true;
            // 
            // SuppliersControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 26, 28);
            Controls.Add(dgvSupplier);
            Controls.Add(pnlForm);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "SuppliersControl";
            Size = new Size(1257, 933);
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
            ((System.ComponentModel.ISupportInitialize)dgvSupplier).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private Button btnAddSupplier;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlCard1;
        private Label lblTotal;
        private Label label4;
        private Panel pnlCard2;
        private Label lblPending;
        private Label label3;
        private Panel pnlCard3;
        private Label lblActiveSupplier;
        private Label label2;
        private Panel pnlForm;
        private Label label11;
        private TextBox txtAddress;
        private TextBox txtPaymentterm;
        private TextBox txtMaterial;
        private TextBox txtPhone;
        private TextBox txtContact;
        private Label label5;
        private Button btnClear;
        private Button btnSave;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label8;
        private TextBox txtName;
        private Label label10;
        private DataGridView dgvSupplier;
        private DataGridViewTextBoxColumn colSupplierId;
        private DataGridViewTextBoxColumn colSupplierName;
        private DataGridViewTextBoxColumn colContactPerson;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colMaterialType;
        private DataGridViewTextBoxColumn colPaymentTerms;
    }
}
