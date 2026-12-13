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
            lblname = new Label();
            txtname = new TextBox();
            lblemail = new Label();
            txtemail = new TextBox();
            lblnumber = new Label();
            tetnumber = new TextBox();
            lblcompany = new Label();
            txtcompany = new TextBox();
            lblconfirmpass = new Label();
            this.lblpass = new Label();
            txtpass = new TextBox();
            txtconfirmpass = new TextBox();
            btnsignup = new Button();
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
            pnllogin.Controls.Add(btnsignup);
            pnllogin.Controls.Add(txtconfirmpass);
            pnllogin.Controls.Add(txtpass);
            pnllogin.Controls.Add(this.lblpass);
            pnllogin.Controls.Add(lblconfirmpass);
            pnllogin.Controls.Add(txtcompany);
            pnllogin.Controls.Add(lblcompany);
            pnllogin.Controls.Add(tetnumber);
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
            // txtname
            // 
            txtname.Location = new Point(29, 42);
            txtname.Name = "txtname";
            txtname.PlaceholderText = "Enter your full name";
            txtname.Size = new Size(232, 23);
            txtname.TabIndex = 9;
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
            // txtemail
            // 
            txtemail.Location = new Point(30, 101);
            txtemail.Name = "txtemail";
            txtemail.PlaceholderText = "Enter your email";
            txtemail.Size = new Size(232, 23);
            txtemail.TabIndex = 11;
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
            // tetnumber
            // 
            tetnumber.Location = new Point(29, 160);
            tetnumber.Name = "tetnumber";
            tetnumber.PlaceholderText = "Enter your Number";
            tetnumber.Size = new Size(232, 23);
            tetnumber.TabIndex = 13;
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
            // txtcompany
            // 
            txtcompany.Location = new Point(29, 214);
            txtcompany.Name = "txtcompany";
            txtcompany.PlaceholderText = "Enter Company name";
            txtcompany.Size = new Size(232, 23);
            txtcompany.TabIndex = 15;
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
            // lblpass
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.Font = new Font("Rockwell", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.lblpass.Location = new Point(30, 250);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new Size(63, 16);
            this.lblpass.TabIndex = 17;
            this.lblpass.Text = "Password";
            // 
            // txtpass
            // 
            txtpass.Location = new Point(29, 269);
            txtpass.Name = "txtpass";
            txtpass.PlaceholderText = "Create password";
            txtpass.Size = new Size(232, 23);
            txtpass.TabIndex = 18;
            // 
            // txtconfirmpass
            // 
            txtconfirmpass.Location = new Point(30, 325);
            txtconfirmpass.Name = "txtconfirmpass";
            txtconfirmpass.PlaceholderText = "Confirm password";
            txtconfirmpass.Size = new Size(232, 23);
            txtconfirmpass.TabIndex = 19;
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
            // 
            // signup
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg_image;
            ClientSize = new Size(1075, 550);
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
        private TextBox tetnumber;
        private Label lblnumber;
        private TextBox txtemail;
        private Label lblemail;
        private TextBox txtconfirmpass;
        private TextBox txtpass;
        private Button btnsignup;
    }
}