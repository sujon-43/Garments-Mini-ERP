namespace MINI_ERP_SYSTEM
{
    partial class EmployeeControl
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

        public EmployeeControl()
        {
            InitializeComponent();

            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(16, 25, 24);
        }
        private Panel pnlEmployeeHeader;
        private Label lblEmployeeSubtitle;
        private Label lblEmployeeTitle;
        private Panel pnlEmployeeCards;
        private Panel pnlTotalEmployees;
        private Panel pnlInactiveEmployees;
        private Panel pnlActiveEmployees;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private Label lblActiveCount;
        private Panel panel1;
        private Label label5;
        private Label lblActiveTitle;
        private Label lblInactiveInfo;
        private Panel panel3;
        private Label label6;
        private Label label7;
        private Panel pnlEmployeeToolbar;
        private TextBox txtSearch;
        private Button btnAddEmployee;
        private Panel pnlEmployeeList;
        private DataGridView dgvEmployees;
        private Label lblDirectoryTitle;
        private DataGridViewTextBoxColumn colEmpID;
        private DataGridViewTextBoxColumn colEmpName;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colDesignation;
    }
}
