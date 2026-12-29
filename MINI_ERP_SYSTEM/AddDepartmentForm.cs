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
         string query = "insert into Departments(DepartmentName)values('" + txtDepartmentName.Text + "')";
        SqlCommand cmd = new SqlCommand(query, conn);
         cmd.ExecuteNonQuery();
         MessageBox.Show("Department added successfully");
        conn.Close();

        }
    }
}
