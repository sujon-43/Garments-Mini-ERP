namespace MINI_ERP_SYSTEM
{
    partial class AddDepartmentForm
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
            pnlDepartmentHeader = new Panel();
            label2 = new Label();
            label1 = new Label();
            txtDepartmentName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            cmbDepartmentHead = new ComboBox();
            label5 = new Label();
            txtDescription = new TextBox();
            label6 = new Label();
            cmbStatus = new ComboBox();
            btnCancelDepartment = new Button();
            btnSaveDepartment = new Button();
            pnlDepartmentHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDepartmentHeader
            // 
            pnlDepartmentHeader.BackColor = Color.FromArgb(16, 44, 41);
            pnlDepartmentHeader.Controls.Add(label2);
            pnlDepartmentHeader.Controls.Add(label1);
            pnlDepartmentHeader.Dock = DockStyle.Top;
            pnlDepartmentHeader.Location = new Point(0, 0);
            pnlDepartmentHeader.Name = "pnlDepartmentHeader";
            pnlDepartmentHeader.Size = new Size(610, 100);
            pnlDepartmentHeader.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(167, 189, 181);
            label2.Location = new Point(27, 55);
            label2.Name = "label2";
            label2.Size = new Size(293, 23);
            label2.TabIndex = 1;
            label2.Text = "Create a new company department";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(318, 40);
            label1.TabIndex = 1;
            label1.Text = "Add New Department";
            // 
            // txtDepartmentName
            // 
            txtDepartmentName.BackColor = Color.FromArgb(36, 59, 64);
            txtDepartmentName.BorderStyle = BorderStyle.FixedSingle;
            txtDepartmentName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDepartmentName.ForeColor = Color.White;
            txtDepartmentName.Location = new Point(30, 158);
            txtDepartmentName.Name = "txtDepartmentName";
            txtDepartmentName.Size = new Size(475, 29);
            txtDepartmentName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.White;
            label3.Location = new Point(30, 125);
            label3.Name = "label3";
            label3.Size = new Size(160, 23);
            label3.TabIndex = 4;
            label3.Text = "Department Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.White;
            label4.Location = new Point(30, 203);
            label4.Name = "label4";
            label4.Size = new Size(155, 23);
            label4.TabIndex = 6;
            label4.Text = "Department Head";
            // 
            // cmbDepartmentHead
            // 
            cmbDepartmentHead.BackColor = Color.FromArgb(36, 59, 64);
            cmbDepartmentHead.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartmentHead.FlatStyle = FlatStyle.Flat;
            cmbDepartmentHead.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbDepartmentHead.ForeColor = Color.White;
            cmbDepartmentHead.FormattingEnabled = true;
            cmbDepartmentHead.Location = new Point(30, 238);
            cmbDepartmentHead.Name = "cmbDepartmentHead";
            cmbDepartmentHead.Size = new Size(173, 29);
            cmbDepartmentHead.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.White;
            label5.Location = new Point(30, 289);
            label5.Name = "label5";
            label5.Size = new Size(102, 23);
            label5.TabIndex = 11;
            label5.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.FromArgb(23, 42, 39);
            txtDescription.ForeColor = Color.White;
            txtDescription.Location = new Point(25, 338);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(475, 90);
            txtDescription.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.White;
            label6.Location = new Point(30, 455);
            label6.Name = "label6";
            label6.Size = new Size(163, 23);
            label6.TabIndex = 13;
            label6.Text = "Department Status";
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
            cmbStatus.Location = new Point(30, 495);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(173, 29);
            cmbStatus.TabIndex = 14;
            // 
            // btnCancelDepartment
            // 
            btnCancelDepartment.BackColor = Color.FromArgb(52, 71, 70);
            btnCancelDepartment.Cursor = Cursors.Hand;
            btnCancelDepartment.FlatAppearance.BorderSize = 0;
            btnCancelDepartment.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnCancelDepartment.FlatStyle = FlatStyle.Flat;
            btnCancelDepartment.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelDepartment.ForeColor = Color.White;
            btnCancelDepartment.Location = new Point(25, 551);
            btnCancelDepartment.Name = "btnCancelDepartment";
            btnCancelDepartment.Size = new Size(165, 45);
            btnCancelDepartment.TabIndex = 25;
            btnCancelDepartment.Text = "Cancel";
            btnCancelDepartment.UseVisualStyleBackColor = false;
            btnCancelDepartment.Click += btnCancelDepartment_Click;
            // 
            // btnSaveDepartment
            // 
            btnSaveDepartment.BackColor = Color.FromArgb(23, 98, 78);
            btnSaveDepartment.Cursor = Cursors.Hand;
            btnSaveDepartment.FlatAppearance.BorderSize = 0;
            btnSaveDepartment.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 134, 107);
            btnSaveDepartment.FlatStyle = FlatStyle.Flat;
            btnSaveDepartment.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveDepartment.ForeColor = Color.White;
            btnSaveDepartment.Location = new Point(281, 551);
            btnSaveDepartment.Name = "btnSaveDepartment";
            btnSaveDepartment.Size = new Size(165, 45);
            btnSaveDepartment.TabIndex = 24;
            btnSaveDepartment.Text = "Save Department";
            btnSaveDepartment.UseVisualStyleBackColor = false;
            btnSaveDepartment.Click += btnSaveDepartment_Click;
            // 
            // AddDepartmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 27, 25);
            ClientSize = new Size(610, 636);
            Controls.Add(btnCancelDepartment);
            Controls.Add(btnSaveDepartment);
            Controls.Add(cmbStatus);
            Controls.Add(label6);
            Controls.Add(txtDescription);
            Controls.Add(label5);
            Controls.Add(cmbDepartmentHead);
            Controls.Add(label4);
            Controls.Add(txtDepartmentName);
            Controls.Add(label3);
            Controls.Add(pnlDepartmentHeader);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddDepartmentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Department";
            pnlDepartmentHeader.ResumeLayout(false);
            pnlDepartmentHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlDepartmentHeader;
        private Label label2;
        private Label label1;
        private TextBox txtDepartmentName;
        private Label label3;
        private Label label4;
        private ComboBox cmbDepartmentHead;
        private Label label5;
        private TextBox txtDescription;
        private Label label6;
        private ComboBox cmbStatus;
        private Button btnCancelDepartment;
        private Button btnSaveDepartment;
    }
}