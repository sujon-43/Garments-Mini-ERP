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
    public partial class CustomerControl : UserControl
    {

        string CustomerId, CustomerName, Company, Phone,
               Email, Country, Address, Status;
        

        public CustomerControl()
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
        }

        private void lblPaid_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void Connect()
        {
            SqlConnection conn = new SqlConnection(
                @"Data Source=localhost\SQLEXPRESS;
                  Initial Catalog=GarmentsERP;
                  Integrated Security=True;
                  TrustServerCertificate=True;");

            //SqlConnection conn = new SqlConnection(
            //    @"Data Source=192.168.0.191,1433;
            //      Initial Catalog=GarmentsERP;
            //      User ID=erpuser;
            //      Password=1234;
            //      TrustServerCertificate=True;");

            conn.Open();

            string query =
                "INSERT INTO Customers " +
                "(CustomerName, Company, Phone, Email, Country, Address, Status, CreatedDate) " +
                "VALUES " +
                "('" + CustomerName + "', '" + Company + "', '" +
                Phone + "', '" + Email + "', '" +
                Country + "', '" + Address + "', '" + Status + "', GETDATE())";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.ExecuteNonQuery();
            dgvCustomers.Rows.Add(
                 CustomerName,
                    Company,
                     Phone,
                    Country,
                    Status
                    );

            MessageBox.Show("Customer added successfully");

            conn.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            lblEmpNameError.Text = "";
            labeCompanyerror.Text = "";
            lblphoneerror.Text = "";
            lblerror.Text = "";
            lblcountry.Text = "";
            lbladress.Text = "";

            if (txtName.Text.Trim() == "")
                lblEmpNameError.Text = "Please enter Customer Name";
            else
                CustomerName = txtName.Text.Trim();

            if (txtCompany.Text.Trim() == "")
                labeCompanyerror.Text = "Please enter Company Name";
            else
                Company = txtCompany.Text.Trim();

            if (txtPhone.Text.Trim() == "")
                lblphoneerror.Text = "Please enter Phone";
            else
                Phone = txtPhone.Text.Trim();

            if (txtEmail.Text.Trim() == "")
                lblerror.Text = "Please enter Email";
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                txtEmail.Text.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                lblerror.Text = "Please enter valid Email";
            else
                Email = txtEmail.Text.Trim();

            if (txtCountry.Text.Trim() == "")
                lblcountry.Text = "Please enter Country";
            else
                Country = txtCountry.Text.Trim();

            if (txtAddress.Text.Trim() == "")
                lbladress.Text = "Please enter Address";
            else
                Address = txtAddress.Text.Trim();

            if (lblEmpNameError.Text == "" &&
                labeCompanyerror.Text == "" &&
                lblphoneerror.Text == "" &&
                lblerror.Text == "" &&
                lblcountry.Text == "" &&
                lbladress.Text == "")
            {
               
                Status = "Active";

                Connect();

                btnClear_Click(null, EventArgs.Empty);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtCompany.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCountry.Clear();
            txtAddress.Clear();

            lblEmpNameError.Text = "";
            labeCompanyerror.Text = "";
            lblphoneerror.Text = "";
            lblerror.Text = "";
            lblcountry.Text = "";
            lbladress.Text = "";

            txtName.Focus();
        }

    }
}
