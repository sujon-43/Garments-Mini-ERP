using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MINI_ERP_SYSTEM
{


    public partial class SuppliersControl : UserControl
    {
        string SupplierName, ContactPerson, Phone, MaterialType, PaymentTerms, Address;
        public void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            String quary = "Insert into Supplier(SupplierName, ContactPerson, Phone, MaterialType, PaymentTerms, Address)values('" + SupplierName + "','" + ContactPerson + "','" + Phone + "','" + MaterialType + "','" + PaymentTerms + "','" + Address + "')";
            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Supplier Added succesfully");
            conn.Close();
        }
        public SuppliersControl()
        {
            InitializeComponent();
            LoadSupplier();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SupplierName = txtName.Text;
            ContactPerson = txtContact.Text;
            Phone = txtPhone.Text;
            MaterialType = txtMaterial.Text;
            PaymentTerms = txtPaymentterm.Text;
            Address = txtAddress.Text;
            Connect();
            LoadSupplier();
        }
        private void LoadSupplier()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            string quary = "select * from Supplier";
            SqlCommand cmd = new SqlCommand(quary, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            dgvSupplier.Rows.Clear();
            while (reader.Read())
            {
                dgvSupplier.Rows.Add(
                reader["SupplierID"],
                reader["SupplierName"],
                reader["ContactPerson"],
                reader["Phone"],
                reader["MaterialType"],
                reader["PaymentTerms"],
                reader["Address"]
                );
            }
            reader.Close();
            conn.Close();

        }
    }
}
