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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            LoadDashboard();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void flowNavigation_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHrSubMenu_Paint(object sender, PaintEventArgs e)
        {

        }



        private void btnHR_Click(object sender, EventArgs e)
        {
            pnlHrSubMenu.Visible = !pnlHrSubMenu.Visible;
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            EmployeeControl employee = new EmployeeControl();
            employee.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(employee);

        }


        private void lblManagement_Click(object sender, EventArgs e)
        {

        }
        private void btnDepartment_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            DepartmentControl department = new DepartmentControl();
            department.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(department);

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm logout = new LoginForm();
            logout.Dock = DockStyle.Fill;
            //logout.WindowState = FormWindowState.Maximized;
            logout.Show();

        }

        private void btnPayroll_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            PayrollControl payroll = new PayrollControl();
            payroll.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(payroll);
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            AttendanceControl attendance = new AttendanceControl();
            attendance.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(attendance);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            CustomerControl customer = new CustomerControl();
            customer.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(customer);
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            SuppliersControl suppliers = new SuppliersControl();
            suppliers.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(suppliers);
        }

        private void btnPurchasing_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            PurchasingControl purchasing = new PurchasingControl();
            purchasing.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(purchasing);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            OrderControl order = new OrderControl();
            order.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(order);
        }

        private void btnProduction_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            ProductionControl production = new ProductionControl();
            production.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(production);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            InventoryControl inventory = new InventoryControl();
            inventory.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(inventory);
        }
        public void LoadDashboard()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;"))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Employees";
                SqlCommand cmd = new SqlCommand(query, conn);
                int totalEmployees = Convert.ToInt32(cmd.ExecuteScalar());
                label2.Text = totalEmployees.ToString();
                lblEmployeeCount.Text = totalEmployees.ToString();
                string orderQuery = "SELECT COUNT(*) FROM OrderProcessing";
                SqlCommand orderCmd = new SqlCommand(orderQuery, conn);
                int totalOrders = Convert.ToInt32(orderCmd.ExecuteScalar());
                lblorder.Text = totalOrders.ToString();
                string productionQuery = "SELECT ISNULL(SUM(QuantityDone), 0) FROM Production WHERE BatchDate = CAST(GETDATE() AS DATE)";
                SqlCommand productionCmd = new SqlCommand(productionQuery, conn);
                int todayProduction = Convert.ToInt32(productionCmd.ExecuteScalar());
                pnlproduction.Text = todayProduction.ToString();

            }

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
        }
    }
}
