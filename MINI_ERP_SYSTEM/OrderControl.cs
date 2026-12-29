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
    public partial class OrderControl : UserControl
    {
        string OrderNo, Customer, Style, Quantity, DeliveryDate, Status;
        public OrderControl()
        {
            InitializeComponent();
            LoadOrder();
            LoadCustomers();
        }
        public void Connect(int customerId)
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            String quary = "Insert into OrderProcessing(OrderNo, Customer, CustomerId, Style, Quantity, DeliveryDate, Status) values('" + OrderNo + "','" + Customer + "','" + customerId + "','" + Style + "','" + Quantity + "','" + DeliveryDate + "','" + Status + "')";
            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Order added succesfully");
            LoadOrder();
            conn.Close();
        }
        public void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;"))
            {
                conn.Open();

                string query = "SELECT CustomerId, CustomerName FROM Customers";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "CustomerId";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            OrderNo = txtOrderNo.Text;
            Customer = cmbCustomer.Text;
            Style = txtStyle.Text;
            Quantity = txtQuantity.Text;
            DeliveryDate = dtpDelivaryDate.Value.ToString("yyyy-MM-dd");
            Status = cmbStatus.Text;
            int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
            Connect(customerId);
        }
        public void LoadOrder()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            string query = "SELECT * FROM OrderProcessing";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            dgvOrderProcessing.Rows.Clear();
            while (reader.Read())
            {
                dgvOrderProcessing.Rows.Add(
                    reader["OrderNo"],
                    reader["Customer"],
                    reader["Style"],
                    reader["Quantity"],
                    Convert.ToDateTime(reader["DeliveryDate"]).ToString("yyyy-MM-dd"),
                    reader["Status"]
                );
            }
            conn.Close();
        }
    }
}
