using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MINI_ERP_SYSTEM
{
    public partial class InventoryControl : UserControl
    {
        string ItemCode, ItemName, Category, Unit, Quantity, ReorderLevel;
        public InventoryControl()
        {
            InitializeComponent();
            LoadInventory();
            LoadStockSummary();


        }
        public void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            String quary = "Insert into Inventory(ItemCode, ItemName, Category, Unit, Quantity, ReorderLevel)values('" + ItemCode + "','" + ItemName + "','" + Category + "','" + Unit + "','" + Quantity + "','" + ReorderLevel + "')";
            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Item added succesfully");
            conn.Close();
        }
      
        private void btnSave_Click(object sender, EventArgs e)
        {
            ItemCode = txtItemCode.Text;
            ItemName = cmbItemName.Text;
            Category = cmbCategory.Text;
            Unit = cmbUnit.Text;
            Quantity = txtQuantity.Text;
            ReorderLevel = txtReorderLevel.Text;
            Connect();
            LoadInventory();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtItemCode.Clear();
            cmbItemName.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            txtQuantity.Clear();
            txtReorderLevel.Clear();
        }
        public void LoadInventory()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            string query = "select * from Inventory";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            dgvInventory.Rows.Clear();
            while (reader.Read())
            {
                dgvInventory.Rows.Add(
                    reader["ItemCode"],
                    reader["ItemName"],
                    reader["Category"],
                    reader["Unit"],
                    reader["Quantity"],
                    reader["ItemCode"],
                    reader["ReorderLevel"]
                );
            }
            reader.Close();
            conn.Close();
        }
        public void LoadStockSummary()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();

            string query = "SELECT COUNT(*) FROM Inventory";
            SqlCommand cmd = new SqlCommand(query, conn);
            lblTotal.Text = cmd.ExecuteScalar().ToString();

            string query2 = "SELECT COUNT(*) FROM Inventory WHERE Quantity > 0 AND Quantity <= ReorderLevel";
            SqlCommand cmd2 = new SqlCommand(query2, conn);
            lblLowStock.Text = cmd2.ExecuteScalar().ToString();

            string query3 = "SELECT COUNT(*) FROM Inventory WHERE Quantity = 0";
            SqlCommand cmd3 = new SqlCommand(query3, conn);
            lblOFStock.Text = cmd3.ExecuteScalar().ToString();

            conn.Close();
        }
    }
}
