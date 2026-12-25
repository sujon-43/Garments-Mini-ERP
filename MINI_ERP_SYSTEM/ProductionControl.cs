using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MINI_ERP_SYSTEM
{

    public partial class ProductionControl : UserControl
    {
        string BatchNo, OrderNo, Stage, Line, QuantityDone, BatchDate;
        public ProductionControl()
        {
            InitializeComponent();
            LoadProduction();
        }
        public void Connect()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            conn.Open();
            string quary = "INSERT INTO Production(BatchNo, OrderNo, Stage, Line, QuantityDone, BatchDate) VALUES('" + BatchNo + "','" + OrderNo + "','" + Stage + "','" + Line + "','" + QuantityDone + "','" + BatchDate + "')";
            SqlCommand cmd = new SqlCommand(quary, conn);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Production batch added succesfully");
            conn.Close();
        }
        public void LoadProduction()
        {
            SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");

            conn.Open();

            string query = "SELECT * FROM Production";

            SqlCommand cmd = new SqlCommand(query, conn);

            SqlDataReader reader = cmd.ExecuteReader();

            dgvOrderProcessing.Rows.Clear();

            while (reader.Read())
            {
                dgvOrderProcessing.Rows.Add(
                    reader["BatchNo"],
                    reader["OrderNo"],
                    reader["Stage"],
                    reader["Line"],
                    reader["QuantityDone"] + " / -",
                    reader["OrderNo"],
                    reader["BatchNo"],
                    reader["QuantityDone"],
                    Convert.ToDateTime(reader["BatchDate"]).ToString("yyyy-MM-dd")
                );
            }

            conn.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            BatchNo = txtBatchNo.Text;
            OrderNo = txtOrderNo.Text;
            Stage = cboStage.Text;
            Line = cboline.Text;
            QuantityDone = txtQuantityDone.Text;
            BatchDate = dtpBatchDate.Value.ToString("yyyy-MM-dd");

            Connect();
        }
    }
}
