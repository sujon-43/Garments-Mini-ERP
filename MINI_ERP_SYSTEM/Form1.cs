using System.Data.SqlClient;
namespace MINI_ERP_SYSTEM
{
    public partial class LoginForm : Form
    {
        private string uname = "Sujon", pass = "1234";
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

            else if (txtUsername.Text == uname && textpass.Text == pass)
            {
                Dashboard Dashboardlogin = new Dashboard();
                Dashboardlogin.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }
}
