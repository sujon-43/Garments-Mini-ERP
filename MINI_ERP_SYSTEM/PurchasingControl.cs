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
            LoadSupplier();
        }

        public void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();

           
            string itemQuery = "SELECT ItemCode FROM Inventory WHERE ItemName = '" + Item + "'";
            SqlCommand itemCmd = new SqlCommand(itemQuery, conn);
            object itemResult = itemCmd.ExecuteScalar();

            if (itemResult == null)
            {
                MessageBox.Show("Item not found");
                conn.Close();
                return;
            }

            string itemCode = itemResult.ToString();

            
            string supplierQuery = "SELECT SupplierId FROM Supplier WHERE SupplierName = '" + Supplier + "'";
            SqlCommand supplierCmd = new SqlCommand(supplierQuery, conn);
            object supplierResult = supplierCmd.ExecuteScalar();

            if (supplierResult == null)
            {
                MessageBox.Show("Supplier not found");
                conn.Close();
                return;
            }

            string supplierId = supplierResult.ToString();
            string idQuery = "SELECT ISNULL(MAX(PoNo), 0) + 1 FROM Purchasing";
            SqlCommand idCmd = new SqlCommand(idQuery, conn);

            PoNo = idCmd.ExecuteScalar().ToString();

            string quary = "Insert into Purchasing(PoNo, Supplier, Item, Quantity, ExpectedDate, Status, SupplierId, ItemCode) values('"
                + PoNo + "','" + Supplier + "','" + Item + "','" + Quantity + "','"
                + ExpectedDate + "','" + Status + "','" + supplierId + "','" + itemCode + "')";

            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            if (Status == "Received")
            {
                string updateQuery = "UPDATE Inventory SET Quantity = Quantity + " + Quantity + " WHERE ItemCode = '" + itemCode + "'";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Inventory Stock Updated");
            }
            

            LoadPurchasing();

            conn.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           
            Supplier = cmbSupplier.Text;
            Item = txtItem.Text;
            Quantity = txtQuantity.Text;
            ExpectedDate = dtpExpectedDate.Value.ToString("yyyy-MM-dd");
            Status = cmbStatus.Text;
           
            Connect();
            LoadPurchasing();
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
        public void LoadSupplier()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();

            string query = "SELECT SupplierId, SupplierName FROM Supplier";
            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            cmbSupplier.DataSource = dt;
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierId";

            conn.Close();
        }


    }
}
