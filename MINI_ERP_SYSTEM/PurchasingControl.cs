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
    public partial class PurchasingControl : UserControl
    {
        string PoNo, Supplier, Item, Quantity, ExpectedDate, Status;
        public PurchasingControl()
        {
            InitializeComponent();
            LoadPurchasing();
        }
        public void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            String quary = "Insert into Purchasing(PoNo, Supplier, Item, Quantity, ExpectedDate, Status)values('" + PoNo + "','" + Supplier + "','" + Item + "','" + Quantity + "','" + ExpectedDate + "','" + Status + "')";
            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Database connecteed succesfully");
            conn.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            PoNo = txtPono.Text;
            Supplier = cmbSupplier.Text;
            Item = txtItem.Text;
            Quantity = txtQuantity.Text;
            ExpectedDate = dtpExpectedDate.Value.ToString("yyyy-MM-dd");
            Status = cmbStatus.Text;
            Connect();
        }
        private void LoadPurchasing()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            string quary = "select * from Purchasing";
            SqlCommand cmd = new SqlCommand(quary, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            dgvPurchasing.Rows.Clear();
            while (reader.Read())
            {
                dgvPurchasing.Rows.Add(
                reader["PoNo"],
                reader["Supplier"],
                reader["Item"],
                reader["Quantity"],
                reader["Status"]);
            }
            reader.Close();
            conn.Close();

        }
        

    }
}
