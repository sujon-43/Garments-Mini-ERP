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
            btnsignup = new Button();
            txtconfirmpass = new TextBox();
            txtpass = new TextBox();
            lblpass = new Label();
            lblconfirmpass = new Label();
            txtcompany = new TextBox();
            lblcompany = new Label();
            tetnumber = new TextBox();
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
            signintext.Location = new Point(429, 36);
            signintext.Name = "signintext";
            signintext.Size = new Size(246, 33);
            signintext.TabIndex = 6;
            signintext.Text = "Register Your Account";
            signintext.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnllogin
            // 
            pnllogin.Controls.Add(btnsignup);
            pnllogin.Controls.Add(txtconfirmpass);
            pnllogin.Controls.Add(txtpass);
            pnllogin.Controls.Add(lblpass);
            pnllogin.Controls.Add(lblconfirmpass);
            pnllogin.Controls.Add(txtcompany);
            pnllogin.Controls.Add(lblcompany);
            pnllogin.Controls.Add(tetnumber);
            pnllogin.Controls.Add(lblnumber);
            pnllogin.Controls.Add(txtemail);
            pnllogin.Controls.Add(lblemail);
            pnllogin.Controls.Add(txtname);
            pnllogin.Controls.Add(lblname);
            pnllogin.Location = new Point(365, 96);
            pnllogin.Margin = new Padding(3, 4, 3, 4);
            pnllogin.Name = "pnllogin";
            pnllogin.Size = new Size(414, 591);
            pnllogin.TabIndex = 7;
            // 
            // btnsignup
            // 
            btnsignup.BackColor = Color.FromArgb(32, 165, 141);
            btnsignup.FlatAppearance.BorderSize = 0;
            btnsignup.FlatStyle = FlatStyle.Flat;
            btnsignup.ForeColor = Color.White;
            btnsignup.Location = new Point(34, 489);
            btnsignup.Margin = new Padding(3, 4, 3, 4);
            btnsignup.Name = "btnsignup";
            btnsignup.Size = new Size(355, 51);
            btnsignup.TabIndex = 20;
            btnsignup.Text = "sign up";
            btnsignup.UseVisualStyleBackColor = false;
            btnsignup.Click += btnsignup_Click_1;
            // 
            // txtconfirmpass
            // 
            txtconfirmpass.Location = new Point(34, 433);
            txtconfirmpass.Margin = new Padding(3, 4, 3, 4);
            txtconfirmpass.Name = "txtconfirmpass";
            txtconfirmpass.PlaceholderText = "Confirm password";
            txtconfirmpass.Size = new Size(265, 27);
            txtconfirmpass.TabIndex = 19;
            // 
            // txtpass
            // 
            txtpass.Location = new Point(33, 359);
            txtpass.Margin = new Padding(3, 4, 3, 4);
            txtpass.Name = "txtpass";
            txtpass.PlaceholderText = "Create password";
            txtpass.Size = new Size(265, 27);
            txtpass.TabIndex = 18;
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(34, 333);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(84, 20);
            lblpass.TabIndex = 17;
            lblpass.Text = "Password";
            // 
            // lblconfirmpass
            // 
            lblconfirmpass.AutoSize = true;
            lblconfirmpass.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblconfirmpass.Location = new Point(33, 408);
            lblconfirmpass.Name = "lblconfirmpass";
            lblconfirmpass.Size = new Size(153, 20);
            lblconfirmpass.TabIndex = 16;
            lblconfirmpass.Text = "Confirm Password";
            // 
            // txtcompany
            // 
            txtcompany.Location = new Point(33, 285);
            txtcompany.Margin = new Padding(3, 4, 3, 4);
            txtcompany.Name = "txtcompany";
            txtcompany.PlaceholderText = "Enter Company name";
            txtcompany.Size = new Size(265, 27);
            txtcompany.TabIndex = 15;
            // 
            // lblcompany
            // 
            lblcompany.AutoSize = true;
            lblcompany.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcompany.Location = new Point(33, 260);
            lblcompany.Name = "lblcompany";
            lblcompany.Size = new Size(134, 20);
            lblcompany.TabIndex = 14;
            lblcompany.Text = "Company name";
            // 
            // tetnumber
            // 
            tetnumber.Location = new Point(33, 213);
            tetnumber.Margin = new Padding(3, 4, 3, 4);
            tetnumber.Name = "tetnumber";
            tetnumber.PlaceholderText = "Enter your Number";
            tetnumber.Size = new Size(265, 27);
            tetnumber.TabIndex = 13;
            // 
            // lblnumber
            // 
            lblnumber.AutoSize = true;
            lblnumber.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblnumber.Location = new Point(33, 188);
            lblnumber.Name = "lblnumber";
            lblnumber.Size = new Size(73, 20);
            lblnumber.TabIndex = 12;
            lblnumber.Text = "Number";
            // 
            // txtemail
            // 
            txtemail.Location = new Point(34, 135);
            txtemail.Margin = new Padding(3, 4, 3, 4);
            txtemail.Name = "txtemail";
            txtemail.PlaceholderText = "Enter your email";
            txtemail.Size = new Size(265, 27);
            txtemail.TabIndex = 11;
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblemail.Location = new Point(33, 109);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(54, 20);
            lblemail.TabIndex = 10;
            lblemail.Text = "Email";
            // 
            // txtname
            // 
            txtname.Location = new Point(33, 56);
            txtname.Margin = new Padding(3, 4, 3, 4);
            txtname.Name = "txtname";
            txtname.PlaceholderText = "Enter your full name";
            txtname.Size = new Size(265, 27);
            txtname.TabIndex = 9;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblname.Location = new Point(33, 31);
            lblname.Name = "lblname";
            lblname.Size = new Size(88, 20);
            lblname.TabIndex = 8;
            lblname.Text = "Full Name";
            // 
            // signup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg_image;
            ClientSize = new Size(1229, 733);
            Controls.Add(pnllogin);
            Controls.Add(signintext);
            Margin = new Padding(3, 4, 3, 4);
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
        private TextBox tetnumber;
        private Label lblnumber;
        private TextBox txtemail;
        private Label lblemail;
        private TextBox txtconfirmpass;
        private TextBox txtpass;
        private Button btnsignup;
    }
}