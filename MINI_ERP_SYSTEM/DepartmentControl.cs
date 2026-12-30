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
    public partial class DepartmentControl : UserControl
    {
        public DepartmentControl()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            LoadDepartments();
        }
        public void LoadDepartments()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");

            conn.Open();

            string quary = "select * from Departments";

            SqlCommand cmd = new SqlCommand(quary, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            dgvDepartments.Rows.Clear();

            while (reader.Read())
            {
                dgvDepartments.Rows.Add(
                    reader["DepartmentID"],
                    reader["DepartmentName"],
                    reader["DepartmentHead"],
                    reader["Description"],
                    reader["Status"]
                );
            }

            conn.Close();
        }
        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            AddDepartmentForm adddept=new AddDepartmentForm();
            adddept.ShowDialog();
            LoadDepartments();
        }
    }
}
