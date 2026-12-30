
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;
namespace MINI_ERP_SYSTEM
{
    public partial class LoginForm : Form
    {
        //private string uname = "Sujon", pass = "1234";
        private void Connect()
        {
               SqlConnection conn = new SqlConnection(
                   @"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
           // SqlConnection conn = new SqlConnection(
      //           @"Data Source=192.168.0.191,1433;
      //Initial Catalog=GarmentsERP;
      //User ID=erpuser;
      //Password=1234;
      //TrustServerCertificate=True;");

            conn.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Email = '" + txtUsername.Text + "' AND Password = '" + textpass.Text + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            int result = (int)cmd.ExecuteScalar();

            conn.Close();

            if (result > 0)
            {
                MessageBox.Show("Login Successful");

                Dashboard Dashboardlogin = new Dashboard();
                Dashboardlogin.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Email or Password");
            }
        }
        public LoginForm()
        {

            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chkRemember_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblContinueWith_Click(object sender, EventArgs e)
        {

        }

        private void lnksignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signup signupForm = new signup();
            signupForm.Show();

            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblUsernameError.Text = lblPasswordError.Text = "";
            if (txtUsername.Text =="" && textpass.Text == "")
            {
                lblUsernameError.Text = "Please enter your username";
                lblPasswordError.Text = "please enter your password";
            }
            else if(txtUsername.Text=="")
            {
                lblUsernameError.Text = "Please enter your username";
            }
            else if (textpass.Text == "")
            {
                lblPasswordError.Text = "please enter your password";
            }
            else
            {
                Connect();
            }
        }
    }
}
