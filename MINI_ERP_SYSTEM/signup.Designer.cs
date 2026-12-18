namespace MINI_ERP_SYSTEM
{
    partial class signup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            signintext = new Label();
            pnllogin = new Panel();
            lblconfirmpasserror = new Label();
            lblpasserror = new Label();
            lblcompanynameerror = new Label();
            lblnumbererror = new Label();
            lblemailerror = new Label();
            lblUsernameError = new Label();
            btnsignup = new Button();
            txtconfirmpass = new TextBox();
            txtpass = new TextBox();
            lblpass = new Label();
            lblconfirmpass = new Label();
            txtcompany = new TextBox();
            lblcompany = new Label();
            txtnumber = new TextBox();
            lblnumber = new Label();
            txtemail = new TextBox();
            lblemail = new Label();
            txtname = new TextBox();
            lblname = new Label();
            pnllogin.SuspendLayout();
            SuspendLayout();
            // 
            // signintext
            // 
            signintext.BackColor = Color.Transparent;
            signintext.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signintext.ForeColor = Color.Transparent;
            signintext.Location = new Point(375, 27);
            signintext.Name = "signintext";
            signintext.Size = new Size(215, 25);
            signintext.TabIndex = 6;
            signintext.Text = "Register Your Account";
            signintext.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnllogin
            // 
            pnllogin.Controls.Add(lblconfirmpasserror);
            pnllogin.Controls.Add(lblpasserror);
            pnllogin.Controls.Add(lblcompanynameerror);
            pnllogin.Controls.Add(lblnumbererror);
            pnllogin.Controls.Add(lblemailerror);
            pnllogin.Controls.Add(lblUsernameError);
            pnllogin.Controls.Add(btnsignup);
            pnllogin.Controls.Add(txtconfirmpass);
            pnllogin.Controls.Add(txtpass);
            pnllogin.Controls.Add(lblpass);
            pnllogin.Controls.Add(lblconfirmpass);
            pnllogin.Controls.Add(txtcompany);
            pnllogin.Controls.Add(lblcompany);
            pnllogin.Controls.Add(txtnumber);
            pnllogin.Controls.Add(lblnumber);
            pnllogin.Controls.Add(txtemail);
            pnllogin.Controls.Add(lblemail);
            pnllogin.Controls.Add(txtname);
            pnllogin.Controls.Add(lblname);
            pnllogin.Location = new Point(319, 72);
            pnllogin.Name = "pnllogin";
            pnllogin.Size = new Size(362, 443);
            pnllogin.TabIndex = 7;
            // 
            // lblconfirmpasserror
            // 
            lblconfirmpasserror.BackColor = Color.Transparent;
            lblconfirmpasserror.ForeColor = Color.FromArgb(255, 107, 107);
            lblconfirmpasserror.Location = new Point(30, 351);
            lblconfirmpasserror.Name = "lblconfirmpasserror";
            lblconfirmpasserror.Size = new Size(178, 13);
            lblconfirmpasserror.TabIndex = 26;
            // 
            // lblpasserror
            // 
            lblpasserror.BackColor = Color.Transparent;
            lblpasserror.ForeColor = Color.FromArgb(255, 107, 107);
            lblpasserror.Location = new Point(30, 295);
            lblpasserror.Name = "lblpasserror";
            lblpasserror.Size = new Size(178, 11);
            lblpasserror.TabIndex = 25;
            // 
            // lblcompanynameerror
            // 
            lblcompanynameerror.BackColor = Color.Transparent;
            lblcompanynameerror.ForeColor = Color.FromArgb(255, 107, 107);
            lblcompanynameerror.Location = new Point(30, 240);
            lblcompanynameerror.Name = "lblcompanynameerror";
            lblcompanynameerror.Size = new Size(178, 10);
            lblcompanynameerror.TabIndex = 24;
            // 
            // lblnumbererror
            // 
            lblnumbererror.BackColor = Color.Transparent;
            lblnumbererror.ForeColor = Color.FromArgb(255, 107, 107);
            lblnumbererror.Location = new Point(29, 185);
            lblnumbererror.Name = "lblnumbererror";
            lblnumbererror.Size = new Size(178, 10);
            lblnumbererror.TabIndex = 23;
            // 
            // lblemailerror
            // 
            lblemailerror.BackColor = Color.Transparent;
            lblemailerror.ForeColor = Color.FromArgb(255, 107, 107);
            lblemailerror.Location = new Point(30, 127);
            lblemailerror.Name = "lblemailerror";
            lblemailerror.Size = new Size(178, 14);
            lblemailerror.TabIndex = 22;
            // 
            // lblUsernameError
            // 
            lblUsernameError.BackColor = Color.Transparent;
            lblUsernameError.ForeColor = Color.FromArgb(255, 107, 107);
            lblUsernameError.Location = new Point(30, 68);
            lblUsernameError.Name = "lblUsernameError";
            lblUsernameError.Size = new Size(178, 14);
            lblUsernameError.TabIndex = 21;
            // 
            // btnsignup
            // 
            btnsignup.BackColor = Color.FromArgb(32, 165, 141);
            btnsignup.FlatAppearance.BorderSize = 0;
            btnsignup.FlatStyle = FlatStyle.Flat;
            btnsignup.ForeColor = Color.White;
            btnsignup.Location = new Point(30, 367);
            btnsignup.Name = "btnsignup";
            btnsignup.Size = new Size(311, 38);
            btnsignup.TabIndex = 20;
            btnsignup.Text = "sign up";
            btnsignup.UseVisualStyleBackColor = false;
            btnsignup.Click += btnsignup_Click_1;
            // 
            // txtconfirmpass
            // 
            txtconfirmpass.Location = new Point(30, 325);
            txtconfirmpass.Name = "txtconfirmpass";
            txtconfirmpass.PlaceholderText = "Confirm password";
            txtconfirmpass.Size = new Size(232, 23);
            txtconfirmpass.TabIndex = 19;
            // 
            // txtpass
            // 
            txtpass.Location = new Point(29, 269);
            txtpass.Name = "txtpass";
            txtpass.PlaceholderText = "Create password";
            txtpass.Size = new Size(232, 23);
            txtpass.TabIndex = 18;
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(30, 250);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(63, 16);
            lblpass.TabIndex = 17;
            lblpass.Text = "Password";
            // 
            // lblconfirmpass
            // 
            lblconfirmpass.AutoSize = true;
            lblconfirmpass.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblconfirmpass.Location = new Point(29, 306);
            lblconfirmpass.Name = "lblconfirmpass";
            lblconfirmpass.Size = new Size(113, 16);
            lblconfirmpass.TabIndex = 16;
            lblconfirmpass.Text = "Confirm Password";
            // 
            // txtcompany
            // 
            txtcompany.Location = new Point(29, 214);
            txtcompany.Name = "txtcompany";
            txtcompany.PlaceholderText = "Enter Company name";
            txtcompany.Size = new Size(232, 23);
            txtcompany.TabIndex = 15;
            // 
            // lblcompany
            // 
            lblcompany.AutoSize = true;
            lblcompany.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcompany.Location = new Point(29, 195);
            lblcompany.Name = "lblcompany";
            lblcompany.Size = new Size(99, 16);
            lblcompany.TabIndex = 14;
            lblcompany.Text = "Company name";
            // 
            // txtnumber
            // 
            txtnumber.Location = new Point(29, 160);
            txtnumber.Name = "txtnumber";
            txtnumber.PlaceholderText = "Enter your Number";
            txtnumber.Size = new Size(232, 23);
            txtnumber.TabIndex = 13;
            // 
            // lblnumber
            // 
            lblnumber.AutoSize = true;
            lblnumber.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblnumber.Location = new Point(29, 141);
            lblnumber.Name = "lblnumber";
            lblnumber.Size = new Size(54, 16);
            lblnumber.TabIndex = 12;
            lblnumber.Text = "Number";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(30, 101);
            txtemail.Name = "txtemail";
            txtemail.PlaceholderText = "Enter your email";
            txtemail.Size = new Size(232, 23);
            txtemail.TabIndex = 11;
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblemail.Location = new Point(29, 82);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(39, 16);
            lblemail.TabIndex = 10;
            lblemail.Text = "Email";
            // 
            // txtname
            // 
            txtname.Location = new Point(29, 42);
            txtname.Name = "txtname";
            txtname.PlaceholderText = "Enter your full name";
            txtname.Size = new Size(232, 23);
            txtname.TabIndex = 9;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblname.Location = new Point(29, 23);
            lblname.Name = "lblname";
            lblname.Size = new Size(64, 16);
            lblname.TabIndex = 8;
            lblname.Text = "Full Name";
            // 
            // signup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg_image;
            ClientSize = new Size(1075, 589);
            Controls.Add(pnllogin);
            Controls.Add(signintext);
            Name = "signup";
            Text = "signup";
            pnllogin.ResumeLayout(false);
            pnllogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label signintext;
        private Panel pnllogin;
        private Label lblname;
        private TextBox txtname;
        private Label lblpass;
        private Label lblconfirmpass;
        private TextBox txtcompany;
        private Label lblcompany;
        private TextBox txtnumber;
        private Label lblnumber;
        private TextBox txtemail;
        private Label lblemail;
        private TextBox txtconfirmpass;
        private TextBox txtpass;
        private Button btnsignup;
        private Label lblemailerror;
        private Label lblUsernameError;
        private Label lblconfirmpasserror;
        private Label lblpasserror;
        private Label lblcompanynameerror;
        private Label lblnumbererror;
    }
}