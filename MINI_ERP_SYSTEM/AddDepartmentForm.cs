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
    public partial class AddDepartmentForm : Form
    { string DepartmentName;
       
        public AddDepartmentForm()
        {
            InitializeComponent();
            LoadDepartmentHeads();
        }

        private void pnlButtonArea_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCancelDepartment_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveDepartment_Click(object sender, EventArgs e)
        {
            Connect();
        }
        private void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");

            conn.Open();

            string query = "insert into Departments(DepartmentName, DepartmentHead, Description, Status) values('" + txtDepartmentName.Text + "','" + cmbDepartmentHead.Text + "','" + txtDescription.Text + "','" + cmbStatus.Text + "')";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Department added successfully");

            txtDepartmentName.Clear();
            txtDescription.Clear();

            conn.Close();
        }
        public void LoadDepartmentHeads()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");

            conn.Open();

            string query = "SELECT EmployeeName FROM Employees";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            cmbDepartmentHead.DataSource = dt;
            cmbDepartmentHead.DisplayMember = "EmployeeName";

            conn.Close();
        }
    }
}
