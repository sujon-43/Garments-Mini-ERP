using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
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

            pnlContent.Controls.Clear();
            EmployeeControl employee = new EmployeeControl();
            employee.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(employee);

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
    }
}
