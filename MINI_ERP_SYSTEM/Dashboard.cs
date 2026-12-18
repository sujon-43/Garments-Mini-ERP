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

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnHR_Click(object sender, EventArgs e)
        {
            pnlHrSubMenu.Visible = !pnlHrSubMenu.Visible;
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            AddEmployeeForm employee = new AddEmployeeForm();
            employee.ShowDialog();

        }

        private void lblManagement_Click(object sender, EventArgs e)
        {

=======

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
>>>>>>> a4ec930 (Department control -add department form design added)
        }
    }
}
