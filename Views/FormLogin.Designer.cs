namespace Millio.Views
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            panelLeft = new System.Windows.Forms.Panel();
            pictureBox2 = new System.Windows.Forms.PictureBox();
            lblSubtitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            btnShowPassword = new System.Windows.Forms.Button();
            btnLogin = new System.Windows.Forms.Button();
            lnkLupaPassword = new System.Windows.Forms.LinkLabel();
            lblBelumAkun = new System.Windows.Forms.Label();
            lnkRegister = new System.Windows.Forms.LinkLabel();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = System.Drawing.Color.Transparent;
            panelLeft.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelLeft.BackgroundImage");
            panelLeft.Controls.Add(pictureBox2);
            panelLeft.Controls.Add(lblSubtitle);
            panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            panelLeft.Location = new System.Drawing.Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new System.Drawing.Size(350, 550);
            panelLeft.TabIndex = 8;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new System.Drawing.Point(160, 85);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new System.Drawing.Size(367, 84);
            pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = System.Drawing.Color.White;
            lblSubtitle.Location = new System.Drawing.Point(25, 464);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(290, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sistem Pencatatan Transaksi\r\nBiaya Penggilingan Komoditas";
            lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
            lblTitle.Location = new System.Drawing.Point(586, 123);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(97, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Login";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            lblUsername.Location = new System.Drawing.Point(455, 190);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(87, 23);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            lblPassword.Location = new System.Drawing.Point(455, 270);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(80, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtUsername.Location = new System.Drawing.Point(455, 215);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(350, 34);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtPassword.Location = new System.Drawing.Point(455, 295);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(295, 34);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;
            // 
            // btnShowPassword
            // 
            btnShowPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
            btnShowPassword.Location = new System.Drawing.Point(755, 295);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new System.Drawing.Size(50, 34);
            btnShowPassword.TabIndex = 9;
            btnShowPassword.Text = "Show";
            btnShowPassword.UseVisualStyleBackColor = true;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(455, 370);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(350, 45);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // lnkLupaPassword
            // 
            lnkLupaPassword.AutoSize = true;
            lnkLupaPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            lnkLupaPassword.LinkColor = System.Drawing.Color.FromArgb(183, 28, 28);
            lnkLupaPassword.Location = new System.Drawing.Point(455, 335);
            lnkLupaPassword.Name = "lnkLupaPassword";
            lnkLupaPassword.Size = new System.Drawing.Size(95, 15);
            lnkLupaPassword.TabIndex = 10;
            lnkLupaPassword.TabStop = true;
            lnkLupaPassword.Text = "Lupa Password?";
            lnkLupaPassword.LinkClicked += lnkLupaPassword_LinkClicked;
            // 
            // lblBelumAkun
            // 
            lblBelumAkun.AutoSize = true;
            lblBelumAkun.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblBelumAkun.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            lblBelumAkun.Location = new System.Drawing.Point(555, 430);
            lblBelumAkun.Name = "lblBelumAkun";
            lblBelumAkun.Size = new System.Drawing.Size(137, 20);
            lblBelumAkun.TabIndex = 6;
            lblBelumAkun.Text = "Belum punya akun?";
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lnkRegister.LinkColor = System.Drawing.Color.FromArgb(27, 94, 32);
            lnkRegister.Location = new System.Drawing.Point(670, 430);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new System.Drawing.Size(54, 20);
            lnkRegister.TabIndex = 7;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Daftar";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // FormLogin
            // 
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(900, 550);
            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnShowPassword);
            Controls.Add(lnkLupaPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblBelumAkun);
            Controls.Add(lnkRegister);
            Controls.Add(panelLeft);
            Name = "FormLogin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Millio - Login";
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lnkLupaPassword;
        private System.Windows.Forms.Label lblBelumAkun;
        private System.Windows.Forms.LinkLabel lnkRegister;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}
