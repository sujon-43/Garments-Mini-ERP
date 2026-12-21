namespace MINI_ERP_SYSTEM
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picLogo = new PictureBox();
            label1 = new Label();
            signintext = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            textpass = new TextBox();
            button1 = new Button();
            chkRemember = new CheckBox();
            lnksignup = new LinkLabel();
            lblContinueWith = new Label();
            btnGoogle = new Button();
            picGoogle = new PictureBox();
            label2 = new Label();
            pnllogin = new Panel();
            lblPasswordError = new Label();
            lblUsernameError = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picGoogle).BeginInit();
            pnllogin.SuspendLayout();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.BackgroundImage = Properties.Resources.erp_logo;
            picLogo.BackgroundImageLayout = ImageLayout.Zoom;
            picLogo.Location = new Point(624, 119);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(85, 47);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(558, 169);
            label1.Name = "label1";
            label1.Size = new Size(217, 37);
            label1.TabIndex = 3;
            label1.Text = "Welcome Back";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // signintext
            // 
            signintext.BackColor = Color.Transparent;
            signintext.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signintext.ForeColor = Color.Transparent;
            signintext.Location = new Point(539, 207);
            signintext.Name = "signintext";
            signintext.Size = new Size(246, 33);
            signintext.TabIndex = 5;
            signintext.Text = "Sign in to access your dashboard";
            signintext.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(23, 27);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(126, 20);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "Username / Email";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(23, 60);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your email or username";
            txtUsername.Size = new Size(371, 29);
            txtUsername.TabIndex = 7;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(23, 120);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password";
            // 
            // textpass
            // 
            textpass.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textpass.Location = new Point(23, 160);
            textpass.Margin = new Padding(3, 4, 3, 4);
            textpass.Name = "textpass";
            textpass.PlaceholderText = "Enter your password";
            textpass.Size = new Size(371, 29);
            textpass.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(32, 165, 141);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(23, 259);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(371, 51);
            button1.TabIndex = 6;
            button1.Text = "sign in";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // chkRemember
            // 
            chkRemember.Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRemember.Location = new Point(23, 219);
            chkRemember.Margin = new Padding(3, 4, 3, 4);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(127, 32);
            chkRemember.TabIndex = 6;
            chkRemember.Text = "Remember me";
            chkRemember.UseVisualStyleBackColor = true;
            chkRemember.CheckedChanged += chkRemember_CheckedChanged;
            // 
            // lnksignup
            // 
            lnksignup.AutoSize = true;
            lnksignup.BackColor = Color.WhiteSmoke;
            lnksignup.LinkBehavior = LinkBehavior.NeverUnderline;
            lnksignup.LinkColor = Color.FromArgb(22, 143, 122);
            lnksignup.Location = new Point(330, 223);
            lnksignup.Name = "lnksignup";
            lnksignup.Size = new Size(59, 20);
            lnksignup.TabIndex = 6;
            lnksignup.TabStop = true;
            lnksignup.Text = "Sign up";
            lnksignup.LinkClicked += lnksignup_LinkClicked;
            // 
            // lblContinueWith
            // 
            lblContinueWith.BackColor = SystemColors.ButtonFace;
            lblContinueWith.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContinueWith.ForeColor = SystemColors.ActiveBorder;
            lblContinueWith.Location = new Point(16, 329);
            lblContinueWith.Name = "lblContinueWith";
            lblContinueWith.Size = new Size(378, 31);
            lblContinueWith.TabIndex = 6;
            lblContinueWith.Text = "───────── OR CONTINUE WITH ─────────";
            lblContinueWith.TextAlign = ContentAlignment.MiddleCenter;
            lblContinueWith.Click += lblContinueWith_Click;
            // 
            // btnGoogle
            // 
            btnGoogle.BackColor = Color.WhiteSmoke;
            btnGoogle.Cursor = Cursors.Hand;
            btnGoogle.FlatAppearance.BorderColor = Color.Gainsboro;
            btnGoogle.FlatAppearance.MouseOverBackColor = Color.WhiteSmoke;
            btnGoogle.FlatStyle = FlatStyle.Flat;
            btnGoogle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGoogle.ForeColor = Color.FromArgb(51, 51, 51);
            btnGoogle.Location = new Point(55, 376);
            btnGoogle.Margin = new Padding(3, 4, 3, 4);
            btnGoogle.Name = "btnGoogle";
            btnGoogle.Size = new Size(307, 55);
            btnGoogle.TabIndex = 6;
            btnGoogle.Text = "Continue with Google";
            btnGoogle.UseVisualStyleBackColor = false;
            // 
            // picGoogle
            // 
            picGoogle.BackColor = Color.Transparent;
            picGoogle.Image = Properties.Resources.google_logi;
            picGoogle.Location = new Point(80, 389);
            picGoogle.Margin = new Padding(3, 4, 3, 4);
            picGoogle.Name = "picGoogle";
            picGoogle.Size = new Size(25, 29);
            picGoogle.SizeMode = PictureBoxSizeMode.Zoom;
            picGoogle.TabIndex = 6;
            picGoogle.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(195, 224);
            label2.Name = "label2";
            label2.Size = new Size(141, 19);
            label2.TabIndex = 6;
            label2.Text = "Dont have account?";
            // 
            // pnllogin
            // 
            pnllogin.Controls.Add(lblPasswordError);
            pnllogin.Controls.Add(lblUsernameError);
            pnllogin.Controls.Add(label2);
            pnllogin.Controls.Add(picGoogle);
            pnllogin.Controls.Add(btnGoogle);
            pnllogin.Controls.Add(lblContinueWith);
            pnllogin.Controls.Add(lnksignup);
            pnllogin.Controls.Add(chkRemember);
            pnllogin.Controls.Add(button1);
            pnllogin.Controls.Add(textpass);
            pnllogin.Controls.Add(lblPassword);
            pnllogin.Controls.Add(txtUsername);
            pnllogin.Controls.Add(lblUsername);
            pnllogin.Location = new Point(459, 265);
            pnllogin.Margin = new Padding(3, 4, 3, 4);
            pnllogin.Name = "pnllogin";
            pnllogin.Size = new Size(417, 449);
            pnllogin.TabIndex = 0;
            // 
            // lblPasswordError
            // 
            lblPasswordError.BackColor = Color.Transparent;
            lblPasswordError.ForeColor = Color.FromArgb(255, 107, 107);
            lblPasswordError.Location = new Point(23, 201);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(203, 23);
            lblPasswordError.TabIndex = 10;
            // 
            // lblUsernameError
            // 
            lblUsernameError.BackColor = Color.Transparent;
            lblUsernameError.ForeColor = Color.FromArgb(255, 107, 107);
            lblUsernameError.Location = new Point(23, 97);
            lblUsernameError.Name = "lblUsernameError";
            lblUsernameError.Size = new Size(203, 23);
            lblUsernameError.TabIndex = 6;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg_image;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1419, 948);
            Controls.Add(signintext);
            Controls.Add(label1);
            Controls.Add(picLogo);
            Controls.Add(pnllogin);
            ForeColor = Color.FromArgb(16, 19, 33);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ERP Login";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picGoogle).EndInit();
            pnllogin.ResumeLayout(false);
            pnllogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox picLogo;
        private Label label1;
        private Label signintext;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox textpass;
        private Button button1;
        private CheckBox chkRemember;
        private LinkLabel lnksignup;
        private Label lblContinueWith;
        private Button btnGoogle;
        private PictureBox picGoogle;
        private Label label2;
        private Panel pnllogin;
        private Label lblPasswordError;
        private Label lblUsernameError;
    }
}
