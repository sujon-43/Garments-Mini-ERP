
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace MINI_ERP_SYSTEM
{
    public partial class signup : Form
    {
        private void Connect()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(
                    @"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;"))
                {
                    conn.Open();

                    string query = @"INSERT INTO Users
                    (FullName, Email, Phone, CompanyName, Password)
                    VALUES
                    (@FullName, @Email, @Phone, @CompanyName, @Password)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@FullName", txtname.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtemail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", tetnumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@CompanyName", txtcompany.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtpass.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account Created Successfully!");

                    txtname.Clear();
                    txtemail.Clear();
                    tetnumber.Clear();
                    txtcompany.Clear();
                    txtpass.Clear();
                    txtconfirmpass.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public signup()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void btnsignup_Click_1(object sender, EventArgs e)
        {
            if (txtname.Text.Trim() == "" ||
                txtemail.Text.Trim() == "" ||
                tetnumber.Text.Trim() == "" ||
                txtcompany.Text.Trim() == "" ||
                txtpass.Text == "" ||
                txtconfirmpass.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (txtpass.Text != txtconfirmpass.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            Connect();
        }
    }
}
