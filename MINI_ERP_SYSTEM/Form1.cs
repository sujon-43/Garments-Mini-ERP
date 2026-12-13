namespace MINI_ERP_SYSTEM
{
    public partial class LoginForm : Form
    {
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
            Dashboard Dashboardlogin = new Dashboard();
            Dashboardlogin.Show();

            this.Hide();
        }
    }
}
