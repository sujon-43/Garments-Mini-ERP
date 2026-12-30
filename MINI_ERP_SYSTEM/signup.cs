
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;


namespace MINI_ERP_SYSTEM
{
    public partial class signup : Form
    {

        string name, email, phone, companyname, pass;

        private void Connect()
        { 
        //    SqlConnection conn = new SqlConnection(
        //        @"Data Source=localhost\SQLEXPRESS;Initial Catalog=GarmentsERP;Integrated Security=True;TrustServerCertificate=True;");
            SqlConnection conn = new SqlConnection(
               @"Data Source=192.168.0.191,1433;
Initial Catalog=GarmentsERP;
User ID=erpuser;
Password=1234;
TrustServerCertificate=True;");

            conn.Open();

            string query = "INSERT INTO Users (FullName, Email, Phone, CompanyName, Password) VALUES ('" + name + "','" + email + "','" + phone + "','" + companyname + "','" + pass + "')";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            //MessageBox.Show("Account Created");
            conn.Close();
        }




        public signup()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }

        private void btnsignup_Click_1(object sender, EventArgs e)
        {
            lblcompanynameerror.Text = lblUsernameError.Text = lblemailerror.Text = lblnumbererror.Text = lblpasserror.Text = lblconfirmpasserror.Text = "";

            if (txtname.Text == "")
                lblUsernameError.Text = "Please enter your name";
            else
                name = txtname.Text;

            if (txtemail.Text == "")
                lblemailerror.Text = "Please enter your email";

            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                txtemail.Text.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblemailerror.Text = "Please enter valid Email";
            }

            else
                email = txtemail.Text;

            if (txtnumber.Text == "")
                lblnumbererror.Text = "Please enter your number";
            else
                phone = txtnumber.Text;

            if (txtcompany.Text == "")
                lblcompanynameerror.Text = "Please enter your company name";
            else
                companyname = txtcompany.Text;

            if (txtpass.Text == "")
                lblpasserror.Text = "Please enter password";
            else
                pass = txtpass.Text;

            if (txtconfirmpass.Text == "")
                lblconfirmpasserror.Text = "Please confirm your password";
            else if (txtpass.Text != txtconfirmpass.Text)
                lblconfirmpasserror.Text = "Password do not match";

            if (lblcompanynameerror.Text == "" &&
                lblUsernameError.Text == "" &&
                lblemailerror.Text == "" &&
                lblnumbererror.Text == "" &&
                lblpasserror.Text == "" &&
                lblconfirmpasserror.Text == "")
            {
                MessageBox.Show("Registation Successful");

                Connect();
                
                LoginForm   login=new LoginForm();
                login.Show();
                
                
                //LoginForm login = new LoginForm();
                //login.ShowDialog();
            }
           
        }
    }
}
    