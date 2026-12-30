namespace MINI_ERP_SYSTEM
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            pnlSide = new Panel();
            picLogo = new PictureBox();
            flowNavigation = new FlowLayoutPanel();
            lblWorkspace = new Label();
            btnDashboard = new Button();
            lblManagement = new Label();
            btnHR = new Button();
            pnlHrSubMenu = new Panel();
            btnPayroll = new Button();
            btnAttendance = new Button();
            btnDepartment = new Button();
            btnEmployee = new Button();
            btnCustomers = new Button();
            btnSuppliers = new Button();
            btnPurchasing = new Button();
            btnOrders = new Button();
            btnProduction = new Button();
            btnInventory = new Button();
            lblSystem = new Label();
            btnReports = new Button();
            btnSettings = new Button();
            pnlFooter = new Panel();
            btnLogout = new Button();
            pnltop = new Panel();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pnlHeader = new Panel();
            label1 = new Label();
            lblWelcome = new Label();
            flpSummaryCards = new FlowLayoutPanel();
            pnlEmployeeCard = new Panel();
            panel1 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            label4 = new Label();
            lblEmployeeCount = new Label();
            pnlEmployeeIcon = new Panel();
            lblEmployeeIcon = new Label();
            lblEmployeeTitle = new Label();
            panel3 = new Panel();
            pnlOrderCard = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblorder = new Label();
            panel5 = new Panel();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel6 = new Panel();
            label9 = new Label();
            label10 = new Label();
            panel7 = new Panel();
            pnlProductionCard = new Panel();
            pnlproduction = new Label();
            panel9 = new Panel();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            panel10 = new Panel();
            label15 = new Label();
            label16 = new Label();
            panel11 = new Panel();
            pnlRevenueCard = new Panel();
            label17 = new Label();
            panel13 = new Panel();
            label18 = new Label();
            label19 = new Label();
            label20 = new Label();
            panel14 = new Panel();
            label21 = new Label();
            label22 = new Label();
            panelproduction = new Panel();
            chartProduction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblProductionTitle = new Label();
            pnlRecentOrders = new Panel();
            lblRecentOrdersTitle = new Label();
            pnlQuickActions = new Panel();
            lblQuickActionsTitle = new Label();
            pnlContent = new Panel();
            pnlSide.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            flowNavigation.SuspendLayout();
            pnlHrSubMenu.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();
            flpSummaryCards.SuspendLayout();
            pnlEmployeeCard.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            pnlEmployeeIcon.SuspendLayout();
            panel3.SuspendLayout();
            pnlOrderCard.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            pnlProductionCard.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            panel11.SuspendLayout();
            pnlRevenueCard.SuspendLayout();
            panel13.SuspendLayout();
            panel14.SuspendLayout();
            panelproduction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartProduction).BeginInit();
            pnlRecentOrders.SuspendLayout();
            pnlQuickActions.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSide
            // 
            pnlSide.BackColor = Color.FromArgb(16, 44, 41);
            pnlSide.Controls.Add(picLogo);
            pnlSide.Controls.Add(flowNavigation);
            pnlSide.Dock = DockStyle.Left;
            pnlSide.Location = new Point(0, 0);
            pnlSide.Margin = new Padding(3, 4, 3, 4);
            pnlSide.Name = "pnlSide";
            pnlSide.Padding = new Padding(14, 16, 14, 16);
            pnlSide.Size = new Size(230, 1055);
            pnlSide.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Dock = DockStyle.Top;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(14, 16);
            picLogo.Margin = new Padding(11, 13, 11, 13);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(202, 93);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // flowNavigation
            // 
            flowNavigation.AutoScroll = true;
            flowNavigation.Controls.Add(lblWorkspace);
            flowNavigation.Controls.Add(btnDashboard);
            flowNavigation.Controls.Add(lblManagement);
            flowNavigation.Controls.Add(btnHR);
            flowNavigation.Controls.Add(pnlHrSubMenu);
            flowNavigation.Controls.Add(btnCustomers);
            flowNavigation.Controls.Add(btnSuppliers);
            flowNavigation.Controls.Add(btnPurchasing);
            flowNavigation.Controls.Add(btnOrders);
            flowNavigation.Controls.Add(btnProduction);
            flowNavigation.Controls.Add(btnInventory);
            flowNavigation.Controls.Add(lblSystem);
            flowNavigation.Controls.Add(btnReports);
            flowNavigation.Controls.Add(btnSettings);
            flowNavigation.Controls.Add(pnlFooter);
            flowNavigation.FlowDirection = FlowDirection.TopDown;
            flowNavigation.Location = new Point(-13, 109);
            flowNavigation.Margin = new Padding(0);
            flowNavigation.Name = "flowNavigation";
            flowNavigation.Padding = new Padding(6, 13, 6, 13);
            flowNavigation.Size = new Size(264, 1129);
            flowNavigation.TabIndex = 0;
            flowNavigation.WrapContents = false;
            flowNavigation.Paint += flowNavigation_Paint;
            // 
            // lblWorkspace
            // 
            lblWorkspace.BackColor = Color.Transparent;
            lblWorkspace.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWorkspace.ForeColor = Color.FromArgb(130, 156, 146);
            lblWorkspace.Location = new Point(12, 24);
            lblWorkspace.Margin = new Padding(6, 11, 0, 3);
            lblWorkspace.Name = "lblWorkspace";
            lblWorkspace.Size = new Size(114, 31);
            lblWorkspace.TabIndex = 0;
            lblWorkspace.Text = "WORKSPACE";
            lblWorkspace.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(23, 98, 78);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 79, 64);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(6, 61);
            btnDashboard.Margin = new Padding(0, 3, 0, 7);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(251, 59);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblManagement
            // 
            lblManagement.BackColor = Color.Transparent;
            lblManagement.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManagement.ForeColor = Color.FromArgb(130, 156, 146);
            lblManagement.Location = new Point(12, 138);
            lblManagement.Margin = new Padding(6, 11, 0, 3);
            lblManagement.Name = "lblManagement";
            lblManagement.Size = new Size(114, 31);
            lblManagement.TabIndex = 1;
            lblManagement.Text = "MANAGEMENT";
            lblManagement.TextAlign = ContentAlignment.MiddleLeft;
            lblManagement.Click += lblManagement_Click;
            // 
            // btnHR
            // 
            btnHR.BackColor = Color.FromArgb(16, 44, 41);
            btnHR.Cursor = Cursors.Hand;
            btnHR.FlatAppearance.BorderSize = 0;
            btnHR.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnHR.FlatStyle = FlatStyle.Flat;
            btnHR.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHR.ForeColor = Color.FromArgb(220, 232, 227);
            btnHR.ImageAlign = ContentAlignment.MiddleLeft;
            btnHR.Location = new Point(9, 176);
            btnHR.Margin = new Padding(3, 4, 3, 4);
            btnHR.Name = "btnHR";
            btnHR.Padding = new Padding(14, 0, 0, 0);
            btnHR.Size = new Size(221, 59);
            btnHR.TabIndex = 0;
            btnHR.Text = "HR Management";
            btnHR.TextAlign = ContentAlignment.MiddleLeft;
            btnHR.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHR.UseVisualStyleBackColor = false;
            btnHR.Click += btnHR_Click;
            // 
            // pnlHrSubMenu
            // 
            pnlHrSubMenu.Controls.Add(btnPayroll);
            pnlHrSubMenu.Controls.Add(btnAttendance);
            pnlHrSubMenu.Controls.Add(btnDepartment);
            pnlHrSubMenu.Controls.Add(btnEmployee);
            pnlHrSubMenu.Location = new Point(9, 243);
            pnlHrSubMenu.Margin = new Padding(3, 4, 3, 4);
            pnlHrSubMenu.Name = "pnlHrSubMenu";
            pnlHrSubMenu.Size = new Size(203, 249);
            pnlHrSubMenu.TabIndex = 1;
            pnlHrSubMenu.Visible = false;
            pnlHrSubMenu.Paint += pnlHrSubMenu_Paint;
            // 
            // btnPayroll
            // 
            btnPayroll.BackColor = Color.FromArgb(16, 44, 41);
            btnPayroll.Cursor = Cursors.Hand;
            btnPayroll.FlatAppearance.BorderSize = 0;
            btnPayroll.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnPayroll.FlatStyle = FlatStyle.Flat;
            btnPayroll.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPayroll.ForeColor = Color.FromArgb(220, 232, 227);
            btnPayroll.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayroll.Location = new Point(-7, 187);
            btnPayroll.Margin = new Padding(3, 4, 3, 4);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Padding = new Padding(14, 0, 0, 0);
            btnPayroll.Size = new Size(221, 59);
            btnPayroll.TabIndex = 5;
            btnPayroll.Text = "Payroll";
            btnPayroll.TextAlign = ContentAlignment.MiddleLeft;
            btnPayroll.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPayroll.UseVisualStyleBackColor = false;
            btnPayroll.Click += btnPayroll_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.FromArgb(16, 44, 41);
            btnAttendance.Cursor = Cursors.Hand;
            btnAttendance.FlatAppearance.BorderSize = 0;
            btnAttendance.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAttendance.ForeColor = Color.FromArgb(220, 232, 227);
            btnAttendance.ImageAlign = ContentAlignment.MiddleLeft;
            btnAttendance.Location = new Point(-9, 124);
            btnAttendance.Margin = new Padding(3, 4, 3, 4);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Padding = new Padding(14, 0, 0, 0);
            btnAttendance.Size = new Size(221, 59);
            btnAttendance.TabIndex = 4;
            btnAttendance.Text = "Attendance";
            btnAttendance.TextAlign = ContentAlignment.MiddleLeft;
            btnAttendance.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAttendance.UseVisualStyleBackColor = false;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnDepartment
            // 
            btnDepartment.BackColor = Color.FromArgb(16, 44, 41);
            btnDepartment.Cursor = Cursors.Hand;
            btnDepartment.FlatAppearance.BorderSize = 0;
            btnDepartment.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnDepartment.FlatStyle = FlatStyle.Flat;
            btnDepartment.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDepartment.ForeColor = Color.FromArgb(220, 232, 227);
            btnDepartment.ImageAlign = ContentAlignment.MiddleLeft;
            btnDepartment.Location = new Point(-8, 61);
            btnDepartment.Margin = new Padding(3, 4, 3, 4);
            btnDepartment.Name = "btnDepartment";
            btnDepartment.Padding = new Padding(14, 0, 0, 0);
            btnDepartment.Size = new Size(221, 59);
            btnDepartment.TabIndex = 3;
            btnDepartment.Text = "Department";
            btnDepartment.TextAlign = ContentAlignment.MiddleLeft;
            btnDepartment.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDepartment.UseVisualStyleBackColor = false;
            btnDepartment.Click += btnDepartment_Click;
            // 
            // btnEmployee
            // 
            btnEmployee.BackColor = Color.FromArgb(16, 44, 41);
            btnEmployee.Cursor = Cursors.Hand;
            btnEmployee.FlatAppearance.BorderSize = 0;
            btnEmployee.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnEmployee.FlatStyle = FlatStyle.Flat;
            btnEmployee.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmployee.ForeColor = Color.FromArgb(220, 232, 227);
            btnEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnEmployee.Location = new Point(-7, 5);
            btnEmployee.Margin = new Padding(3, 4, 3, 4);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Padding = new Padding(14, 0, 0, 0);
            btnEmployee.Size = new Size(221, 59);
            btnEmployee.TabIndex = 2;
            btnEmployee.Text = "Employee";
            btnEmployee.TextAlign = ContentAlignment.MiddleLeft;
            btnEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEmployee.UseVisualStyleBackColor = false;
            btnEmployee.Click += btnEmployee_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.FromArgb(16, 44, 41);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCustomers.ForeColor = Color.FromArgb(220, 232, 227);
            btnCustomers.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomers.Location = new Point(9, 500);
            btnCustomers.Margin = new Padding(3, 4, 3, 4);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(14, 0, 0, 0);
            btnCustomers.Size = new Size(221, 59);
            btnCustomers.TabIndex = 1;
            btnCustomers.Text = "Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.FromArgb(16, 44, 41);
            btnSuppliers.Cursor = Cursors.Hand;
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSuppliers.ForeColor = Color.FromArgb(220, 232, 227);
            btnSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.Location = new Point(9, 567);
            btnSuppliers.Margin = new Padding(3, 4, 3, 4);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Padding = new Padding(14, 0, 0, 0);
            btnSuppliers.Size = new Size(221, 59);
            btnSuppliers.TabIndex = 2;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.TextAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnPurchasing
            // 
            btnPurchasing.BackColor = Color.FromArgb(16, 44, 41);
            btnPurchasing.Cursor = Cursors.Hand;
            btnPurchasing.FlatAppearance.BorderSize = 0;
            btnPurchasing.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnPurchasing.FlatStyle = FlatStyle.Flat;
            btnPurchasing.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPurchasing.ForeColor = Color.FromArgb(220, 232, 227);
            btnPurchasing.ImageAlign = ContentAlignment.MiddleLeft;
            btnPurchasing.Location = new Point(9, 634);
            btnPurchasing.Margin = new Padding(3, 4, 3, 4);
            btnPurchasing.Name = "btnPurchasing";
            btnPurchasing.Padding = new Padding(14, 0, 0, 0);
            btnPurchasing.Size = new Size(221, 59);
            btnPurchasing.TabIndex = 3;
            btnPurchasing.Text = "Purchasing";
            btnPurchasing.TextAlign = ContentAlignment.MiddleLeft;
            btnPurchasing.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPurchasing.UseVisualStyleBackColor = false;
            btnPurchasing.Click += btnPurchasing_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(16, 44, 41);
            btnOrders.Cursor = Cursors.Hand;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrders.ForeColor = Color.FromArgb(220, 232, 227);
            btnOrders.ImageAlign = ContentAlignment.MiddleLeft;
            btnOrders.Location = new Point(9, 701);
            btnOrders.Margin = new Padding(3, 4, 3, 4);
            btnOrders.Name = "btnOrders";
            btnOrders.Padding = new Padding(14, 0, 0, 0);
            btnOrders.Size = new Size(221, 59);
            btnOrders.TabIndex = 4;
            btnOrders.Text = "Order Processing";
            btnOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnProduction
            // 
            btnProduction.BackColor = Color.FromArgb(16, 44, 41);
            btnProduction.Cursor = Cursors.Hand;
            btnProduction.FlatAppearance.BorderSize = 0;
            btnProduction.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnProduction.FlatStyle = FlatStyle.Flat;
            btnProduction.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnProduction.ForeColor = Color.FromArgb(220, 232, 227);
            btnProduction.ImageAlign = ContentAlignment.MiddleLeft;
            btnProduction.Location = new Point(9, 768);
            btnProduction.Margin = new Padding(3, 4, 3, 4);
            btnProduction.Name = "btnProduction";
            btnProduction.Padding = new Padding(14, 0, 0, 0);
            btnProduction.Size = new Size(221, 59);
            btnProduction.TabIndex = 5;
            btnProduction.Text = "Production";
            btnProduction.TextAlign = ContentAlignment.MiddleLeft;
            btnProduction.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnProduction.UseVisualStyleBackColor = false;
            btnProduction.Click += btnProduction_Click;
            // 
            // btnInventory
            // 
            btnInventory.BackColor = Color.FromArgb(16, 44, 41);
            btnInventory.Cursor = Cursors.Hand;
            btnInventory.FlatAppearance.BorderSize = 0;
            btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInventory.ForeColor = Color.FromArgb(220, 232, 227);
            btnInventory.ImageAlign = ContentAlignment.MiddleLeft;
            btnInventory.Location = new Point(9, 835);
            btnInventory.Margin = new Padding(3, 4, 3, 4);
            btnInventory.Name = "btnInventory";
            btnInventory.Padding = new Padding(14, 0, 0, 0);
            btnInventory.Size = new Size(221, 59);
            btnInventory.TabIndex = 6;
            btnInventory.Text = "Inventory";
            btnInventory.TextAlign = ContentAlignment.MiddleLeft;
            btnInventory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInventory.UseVisualStyleBackColor = false;
            btnInventory.Click += btnInventory_Click;
            // 
            // lblSystem
            // 
            lblSystem.BackColor = Color.Transparent;
            lblSystem.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystem.ForeColor = Color.FromArgb(130, 156, 146);
            lblSystem.Location = new Point(12, 909);
            lblSystem.Margin = new Padding(6, 11, 0, 3);
            lblSystem.Name = "lblSystem";
            lblSystem.Size = new Size(114, 31);
            lblSystem.TabIndex = 7;
            lblSystem.Text = "SYSTEM";
            lblSystem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(16, 44, 41);
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReports.ForeColor = Color.FromArgb(220, 232, 227);
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(9, 947);
            btnReports.Margin = new Padding(3, 4, 3, 4);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(14, 0, 0, 0);
            btnReports.Size = new Size(221, 59);
            btnReports.TabIndex = 8;
            btnReports.Text = "Reports & Analytics";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.FromArgb(16, 44, 41);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSettings.ForeColor = Color.FromArgb(220, 232, 227);
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(9, 1014);
            btnSettings.Margin = new Padding(3, 4, 3, 4);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(14, 0, 0, 0);
            btnSettings.Size = new Size(221, 59);
            btnSettings.TabIndex = 9;
            btnSettings.Text = "Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnLogout);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(9, 1081);
            pnlFooter.Margin = new Padding(3, 4, 3, 4);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(245, 183);
            pnlFooter.TabIndex = 10;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(16, 44, 41);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 70, 61);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(220, 232, 227);
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 0);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(14, 0, 0, 0);
            btnLogout.Size = new Size(221, 49);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnltop
            // 
            pnltop.BackColor = Color.FromArgb(20, 32, 31);
            pnltop.Dock = DockStyle.Top;
            pnltop.Location = new Point(230, 0);
            pnltop.Margin = new Padding(3, 4, 3, 4);
            pnltop.Name = "pnltop";
            pnltop.Size = new Size(1480, 109);
            pnltop.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(11, 32, 34);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Location = new Point(37, 8);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1029, 107);
            pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(167, 185, 190);
            label1.Location = new Point(19, 60);
            label1.Name = "label1";
            label1.Size = new Size(364, 23);
            label1.TabIndex = 1;
            label1.Text = "Here's what's happening in your factory today.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(53, 217, 208);
            lblWelcome.Location = new Point(19, 13);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(312, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Back, Admin!";
            lblWelcome.UseMnemonic = false;
            // 
            // flpSummaryCards
            // 
            flpSummaryCards.BackColor = Color.FromArgb(7, 23, 25);
            flpSummaryCards.Controls.Add(pnlEmployeeCard);
            flpSummaryCards.Controls.Add(panel3);
            flpSummaryCards.Controls.Add(panel7);
            flpSummaryCards.Controls.Add(panel11);
            flpSummaryCards.Location = new Point(37, 153);
            flpSummaryCards.Margin = new Padding(3, 4, 3, 4);
            flpSummaryCards.Name = "flpSummaryCards";
            flpSummaryCards.Size = new Size(1371, 180);
            flpSummaryCards.TabIndex = 1;
            flpSummaryCards.WrapContents = false;
            // 
            // pnlEmployeeCard
            // 
            pnlEmployeeCard.BackColor = Color.FromArgb(16, 59, 54);
            pnlEmployeeCard.BorderStyle = BorderStyle.FixedSingle;
            pnlEmployeeCard.Controls.Add(panel1);
            pnlEmployeeCard.Controls.Add(lblEmployeeCount);
            pnlEmployeeCard.Controls.Add(pnlEmployeeIcon);
            pnlEmployeeCard.Controls.Add(lblEmployeeTitle);
            pnlEmployeeCard.Location = new Point(9, 7);
            pnlEmployeeCard.Margin = new Padding(9, 7, 9, 7);
            pnlEmployeeCard.Name = "pnlEmployeeCard";
            pnlEmployeeCard.Size = new Size(320, 159);
            pnlEmployeeCard.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(16, 59, 54);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(-1, -1);
            panel1.Margin = new Padding(9, 7, 9, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 159);
            panel1.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(133, 72);
            label2.Name = "label2";
            label2.Size = new Size(92, 54);
            label2.TabIndex = 2;
            label2.Text = "248";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(8, 127, 112);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(17, 33);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(63, 73);
            panel2.TabIndex = 0;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(63, 73);
            label3.TabIndex = 0;
            label3.Text = "👥";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(184, 209, 206);
            label4.Location = new Point(110, 33);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 3;
            label4.Text = "Total Employees";
            // 
            // lblEmployeeCount
            // 
            lblEmployeeCount.AutoSize = true;
            lblEmployeeCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeCount.Location = new Point(133, 72);
            lblEmployeeCount.Name = "lblEmployeeCount";
            lblEmployeeCount.Size = new Size(92, 54);
            lblEmployeeCount.TabIndex = 2;
            lblEmployeeCount.Text = "248";
            // 
            // pnlEmployeeIcon
            // 
            pnlEmployeeIcon.BackColor = Color.FromArgb(8, 127, 112);
            pnlEmployeeIcon.Controls.Add(lblEmployeeIcon);
            pnlEmployeeIcon.Location = new Point(17, 33);
            pnlEmployeeIcon.Margin = new Padding(3, 4, 3, 4);
            pnlEmployeeIcon.Name = "pnlEmployeeIcon";
            pnlEmployeeIcon.Size = new Size(63, 73);
            pnlEmployeeIcon.TabIndex = 0;
            // 
            // lblEmployeeIcon
            // 
            lblEmployeeIcon.Dock = DockStyle.Fill;
            lblEmployeeIcon.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeeIcon.Location = new Point(0, 0);
            lblEmployeeIcon.Name = "lblEmployeeIcon";
            lblEmployeeIcon.Size = new Size(63, 73);
            lblEmployeeIcon.TabIndex = 0;
            lblEmployeeIcon.Text = "👥";
            lblEmployeeIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmployeeTitle
            // 
            lblEmployeeTitle.AutoSize = true;
            lblEmployeeTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeeTitle.ForeColor = Color.FromArgb(184, 209, 206);
            lblEmployeeTitle.Location = new Point(110, 33);
            lblEmployeeTitle.Name = "lblEmployeeTitle";
            lblEmployeeTitle.Size = new Size(147, 25);
            lblEmployeeTitle.TabIndex = 3;
            lblEmployeeTitle.Text = "Total Employees";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(16, 59, 54);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(pnlOrderCard);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(label10);
            panel3.Location = new Point(347, 7);
            panel3.Margin = new Padding(9, 7, 9, 7);
            panel3.Name = "panel3";
            panel3.Size = new Size(320, 159);
            panel3.TabIndex = 5;
            // 
            // pnlOrderCard
            // 
            pnlOrderCard.BackColor = Color.FromArgb(18, 47, 73);
            pnlOrderCard.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderCard.Controls.Add(flowLayoutPanel1);
            pnlOrderCard.Controls.Add(lblorder);
            pnlOrderCard.Controls.Add(panel5);
            pnlOrderCard.Controls.Add(label7);
            pnlOrderCard.Location = new Point(-1, -1);
            pnlOrderCard.Margin = new Padding(9, 7, 9, 7);
            pnlOrderCard.Name = "pnlOrderCard";
            pnlOrderCard.Size = new Size(320, 159);
            pnlOrderCard.TabIndex = 4;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(158, 29);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(8, 8);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // lblorder
            // 
            lblorder.AutoSize = true;
            lblorder.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblorder.Location = new Point(114, 72);
            lblorder.Name = "lblorder";
            lblorder.Size = new Size(92, 54);
            lblorder.TabIndex = 2;
            lblorder.Text = "126";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(8, 127, 112);
            panel5.Controls.Add(label6);
            panel5.Location = new Point(17, 33);
            panel5.Margin = new Padding(3, 4, 3, 4);
            panel5.Name = "panel5";
            panel5.Size = new Size(63, 73);
            panel5.TabIndex = 0;
            // 
            // label6
            // 
            label6.BackColor = Color.FromArgb(23, 99, 177);
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 73);
            label6.TabIndex = 0;
            label6.Text = "\U0001f6d2";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(184, 209, 206);
            label7.Location = new Point(114, 33);
            label7.Name = "label7";
            label7.Size = new Size(114, 25);
            label7.TabIndex = 3;
            label7.Text = "Total Orders";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(133, 72);
            label8.Name = "label8";
            label8.Size = new Size(92, 54);
            label8.TabIndex = 2;
            label8.Text = "248";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(8, 127, 112);
            panel6.Controls.Add(label9);
            panel6.Location = new Point(17, 33);
            panel6.Margin = new Padding(3, 4, 3, 4);
            panel6.Name = "panel6";
            panel6.Size = new Size(63, 73);
            panel6.TabIndex = 0;
            // 
            // label9
            // 
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(63, 73);
            label9.TabIndex = 0;
            label9.Text = "👥";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(184, 209, 206);
            label10.Location = new Point(110, 33);
            label10.Name = "label10";
            label10.Size = new Size(147, 25);
            label10.TabIndex = 3;
            label10.Text = "Total Employees";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(16, 59, 54);
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(pnlProductionCard);
            panel7.Controls.Add(label14);
            panel7.Controls.Add(panel10);
            panel7.Controls.Add(label16);
            panel7.Location = new Point(685, 7);
            panel7.Margin = new Padding(9, 7, 9, 7);
            panel7.Name = "panel7";
            panel7.Size = new Size(320, 159);
            panel7.TabIndex = 5;
            // 
            // pnlProductionCard
            // 
            pnlProductionCard.BackColor = Color.FromArgb(48, 43, 32);
            pnlProductionCard.BorderStyle = BorderStyle.FixedSingle;
            pnlProductionCard.Controls.Add(pnlproduction);
            pnlProductionCard.Controls.Add(panel9);
            pnlProductionCard.Controls.Add(label13);
            pnlProductionCard.Location = new Point(-1, -1);
            pnlProductionCard.Margin = new Padding(9, 7, 9, 7);
            pnlProductionCard.Name = "pnlProductionCard";
            pnlProductionCard.Size = new Size(320, 159);
            pnlProductionCard.TabIndex = 4;
            // 
            // pnlproduction
            // 
            pnlproduction.AutoSize = true;
            pnlproduction.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlproduction.Location = new Point(133, 72);
            pnlproduction.Name = "pnlproduction";
            pnlproduction.Size = new Size(115, 54);
            pnlproduction.TabIndex = 2;
            pnlproduction.Text = "8450";
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(8, 127, 112);
            panel9.Controls.Add(label12);
            panel9.Location = new Point(17, 33);
            panel9.Margin = new Padding(3, 4, 3, 4);
            panel9.Name = "panel9";
            panel9.Size = new Size(63, 73);
            panel9.TabIndex = 0;
            // 
            // label12
            // 
            label12.BackColor = Color.FromArgb(168, 108, 11);
            label12.Dock = DockStyle.Fill;
            label12.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(0, 0);
            label12.Name = "label12";
            label12.Size = new Size(63, 73);
            label12.TabIndex = 0;
            label12.Text = "🏭";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(184, 209, 206);
            label13.Location = new Point(110, 33);
            label13.Name = "label13";
            label13.Size = new Size(159, 25);
            label13.TabIndex = 3;
            label13.Text = "\tProduction Today";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(133, 72);
            label14.Name = "label14";
            label14.Size = new Size(92, 54);
            label14.TabIndex = 2;
            label14.Text = "248";
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(8, 127, 112);
            panel10.Controls.Add(label15);
            panel10.Location = new Point(17, 33);
            panel10.Margin = new Padding(3, 4, 3, 4);
            panel10.Name = "panel10";
            panel10.Size = new Size(63, 73);
            panel10.TabIndex = 0;
            // 
            // label15
            // 
            label15.Dock = DockStyle.Fill;
            label15.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(0, 0);
            label15.Name = "label15";
            label15.Size = new Size(63, 73);
            label15.TabIndex = 0;
            label15.Text = "👥";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.FromArgb(184, 209, 206);
            label16.Location = new Point(110, 33);
            label16.Name = "label16";
            label16.Size = new Size(147, 25);
            label16.TabIndex = 3;
            label16.Text = "Total Employees";
            // 
            // panel11
            // 
            panel11.BackColor = Color.FromArgb(16, 59, 54);
            panel11.BorderStyle = BorderStyle.FixedSingle;
            panel11.Controls.Add(pnlRevenueCard);
            panel11.Controls.Add(label20);
            panel11.Controls.Add(panel14);
            panel11.Controls.Add(label22);
            panel11.Location = new Point(1023, 7);
            panel11.Margin = new Padding(9, 7, 9, 7);
            panel11.Name = "panel11";
            panel11.Size = new Size(320, 159);
            panel11.TabIndex = 5;
            // 
            // pnlRevenueCard
            // 
            pnlRevenueCard.BackColor = Color.FromArgb(48, 35, 68);
            pnlRevenueCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRevenueCard.Controls.Add(label17);
            pnlRevenueCard.Controls.Add(panel13);
            pnlRevenueCard.Controls.Add(label19);
            pnlRevenueCard.Location = new Point(-1, -1);
            pnlRevenueCard.Margin = new Padding(9, 7, 9, 7);
            pnlRevenueCard.Name = "pnlRevenueCard";
            pnlRevenueCard.Size = new Size(320, 159);
            pnlRevenueCard.TabIndex = 4;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(133, 72);
            label17.Name = "label17";
            label17.Size = new Size(126, 54);
            label17.TabIndex = 2;
            label17.Text = "$12.5";
            // 
            // panel13
            // 
            panel13.BackColor = Color.FromArgb(8, 127, 112);
            panel13.Controls.Add(label18);
            panel13.Location = new Point(17, 33);
            panel13.Margin = new Padding(3, 4, 3, 4);
            panel13.Name = "panel13";
            panel13.Size = new Size(63, 73);
            panel13.TabIndex = 0;
            // 
            // label18
            // 
            label18.BackColor = Color.FromArgb(99, 58, 148);
            label18.Dock = DockStyle.Fill;
            label18.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(0, 0);
            label18.Name = "label18";
            label18.Size = new Size(63, 73);
            label18.TabIndex = 0;
            label18.Text = "$";
            label18.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.FromArgb(184, 209, 206);
            label19.Location = new Point(110, 33);
            label19.Name = "label19";
            label19.Size = new Size(128, 25);
            label19.TabIndex = 3;
            label19.Text = "Total Revenue";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(133, 72);
            label20.Name = "label20";
            label20.Size = new Size(92, 54);
            label20.TabIndex = 2;
            label20.Text = "248";
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(8, 127, 112);
            panel14.Controls.Add(label21);
            panel14.Location = new Point(17, 33);
            panel14.Margin = new Padding(3, 4, 3, 4);
            panel14.Name = "panel14";
            panel14.Size = new Size(63, 73);
            panel14.TabIndex = 0;
            // 
            // label21
            // 
            label21.Dock = DockStyle.Fill;
            label21.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(0, 0);
            label21.Name = "label21";
            label21.Size = new Size(63, 73);
            label21.TabIndex = 0;
            label21.Text = "👥";
            label21.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.FromArgb(184, 209, 206);
            label22.Location = new Point(110, 33);
            label22.Name = "label22";
            label22.Size = new Size(147, 25);
            label22.TabIndex = 3;
            label22.Text = "Total Employees";
            // 
            // panelproduction
            // 
            panelproduction.BackColor = Color.FromArgb(16, 37, 40);
            panelproduction.BorderStyle = BorderStyle.FixedSingle;
            panelproduction.Controls.Add(chartProduction);
            panelproduction.Controls.Add(lblProductionTitle);
            panelproduction.Location = new Point(37, 364);
            panelproduction.Margin = new Padding(3, 4, 3, 4);
            panelproduction.Name = "panelproduction";
            panelproduction.Size = new Size(1371, 293);
            panelproduction.TabIndex = 2;
            // 
            // chartProduction
            // 
            chartProduction.BackColor = Color.FromArgb(16, 37, 40);
            chartProduction.BorderlineColor = Color.FromArgb(16, 37, 40);
            chartProduction.BorderlineWidth = 0;
            chartArea1.BackColor = Color.FromArgb(16, 37, 40);
            chartArea1.BorderColor = Color.FromArgb(16, 37, 40);
            chartArea1.Name = "ChartArea1";
            chartProduction.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartProduction.Legends.Add(legend1);
            chartProduction.Location = new Point(24, 67);
            chartProduction.Margin = new Padding(3, 4, 3, 4);
            chartProduction.Name = "chartProduction";
            chartProduction.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.YValuesPerPoint = 2;
            chartProduction.Series.Add(series1);
            chartProduction.Size = new Size(1314, 200);
            chartProduction.TabIndex = 4;
            // 
            // lblProductionTitle
            // 
            lblProductionTitle.AutoSize = true;
            lblProductionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductionTitle.Location = new Point(17, 20);
            lblProductionTitle.Name = "lblProductionTitle";
            lblProductionTitle.Size = new Size(292, 28);
            lblProductionTitle.TabIndex = 3;
            lblProductionTitle.Text = "Production Trend (This Week)";
            // 
            // pnlRecentOrders
            // 
            pnlRecentOrders.BackColor = Color.FromArgb(16, 37, 40);
            pnlRecentOrders.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentOrders.Controls.Add(lblRecentOrdersTitle);
            pnlRecentOrders.Location = new Point(40, 700);
            pnlRecentOrders.Margin = new Padding(3, 4, 3, 4);
            pnlRecentOrders.Name = "pnlRecentOrders";
            pnlRecentOrders.Size = new Size(834, 306);
            pnlRecentOrders.TabIndex = 3;
            // 
            // lblRecentOrdersTitle
            // 
            lblRecentOrdersTitle.AutoSize = true;
            lblRecentOrdersTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentOrdersTitle.Location = new Point(15, 31);
            lblRecentOrdersTitle.Name = "lblRecentOrdersTitle";
            lblRecentOrdersTitle.Size = new Size(146, 28);
            lblRecentOrdersTitle.TabIndex = 0;
            lblRecentOrdersTitle.Text = "Recent Orders";
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.FromArgb(16, 37, 40);
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(lblQuickActionsTitle);
            pnlQuickActions.Location = new Point(911, 700);
            pnlQuickActions.Margin = new Padding(3, 4, 3, 4);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(497, 306);
            pnlQuickActions.TabIndex = 4;
            // 
            // lblQuickActionsTitle
            // 
            lblQuickActionsTitle.AutoSize = true;
            lblQuickActionsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActionsTitle.Location = new Point(25, 29);
            lblQuickActionsTitle.Name = "lblQuickActionsTitle";
            lblQuickActionsTitle.Size = new Size(212, 28);
            lblQuickActionsTitle.TabIndex = 1;
            lblQuickActionsTitle.Text = "Quick Actions & Alerts";
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlQuickActions);
            pnlContent.Controls.Add(pnlRecentOrders);
            pnlContent.Controls.Add(panelproduction);
            pnlContent.Controls.Add(flpSummaryCards);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 109);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1480, 946);
            pnlContent.TabIndex = 1;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 25, 24);
            ClientSize = new Size(1710, 1055);
            Controls.Add(pnlContent);
            Controls.Add(pnltop);
            Controls.Add(pnlSide);
            ForeColor = Color.White;
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1369, 915);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GarmentsPro ERP";
            WindowState = FormWindowState.Maximized;
            pnlSide.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            flowNavigation.ResumeLayout(false);
            pnlHrSubMenu.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpSummaryCards.ResumeLayout(false);
            pnlEmployeeCard.ResumeLayout(false);
            pnlEmployeeCard.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            pnlEmployeeIcon.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlOrderCard.ResumeLayout(false);
            pnlOrderCard.PerformLayout();
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            pnlProductionCard.ResumeLayout(false);
            pnlProductionCard.PerformLayout();
            panel9.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            pnlRevenueCard.ResumeLayout(false);
            pnlRevenueCard.PerformLayout();
            panel13.ResumeLayout(false);
            panel14.ResumeLayout(false);
            panelproduction.ResumeLayout(false);
            panelproduction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartProduction).EndInit();
            pnlRecentOrders.ResumeLayout(false);
            pnlRecentOrders.PerformLayout();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSide;
        private Panel pnltop;
        private PictureBox picLogo;
        private FlowLayoutPanel flowNavigation;
        private Label lblWorkspace;
        private Button btnDashboard;
        private Button btnHR;
        private Button btnCustomers;
        private Button btnSuppliers;
        private Button btnPurchasing;
        private Button btnOrders;
        private Button btnProduction;
        private Button btnInventory;
        private Label lblManagement;
        private Label lblSystem;
        private Button btnReports;
        private Button btnSettings;
        private Panel pnlFooter;
        private Button btnLogout;
        private Panel panel8;
        private Label label11;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel pnlHrSubMenu;
        private Button btnEmployee;
        private Button btnAttendance;
        private Button btnPayroll;
        private Button btnDepartment;
        private Panel pnlHeader;
        private Label label1;
        private Label lblWelcome;
        private FlowLayoutPanel flpSummaryCards;
        private Panel pnlEmployeeCard;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private Label lblEmployeeCount;
        private Panel pnlEmployeeIcon;
        private Label lblEmployeeIcon;
        private Label lblEmployeeTitle;
        private Panel panel3;
        private Panel pnlOrderCard;
        private Label lblorder;
        private Panel panel5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Panel panel6;
        private Label label9;
        private Label label10;
        private Panel panel7;
        private Panel pnlProductionCard;
        private Label pnlproduction;
        private Panel panel9;
        private Label label12;
        private Label label13;
        private Label label14;
        private Panel panel10;
        private Label label15;
        private Label label16;
        private Panel panel11;
        private Panel pnlRevenueCard;
        private Label label17;
        private Panel panel13;
        private Label label18;
        private Label label19;
        private Label label20;
        private Panel panel14;
        private Label label21;
        private Label label22;
        private Panel panelproduction;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProduction;
        private Label lblProductionTitle;
        private Panel pnlRecentOrders;
        private Label lblRecentOrdersTitle;
        private Panel pnlQuickActions;
        private Label lblQuickActionsTitle;
        private Panel pnlContent;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}