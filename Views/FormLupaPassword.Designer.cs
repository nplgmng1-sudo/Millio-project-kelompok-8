namespace Millio.Views
{
    partial class FormLupaPassword
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblNoTelp = new System.Windows.Forms.Label();
            txtNoTelp = new System.Windows.Forms.TextBox();
            lblNewPassword = new System.Windows.Forms.Label();
            txtNewPassword = new System.Windows.Forms.TextBox();
            btnShowNewPassword = new System.Windows.Forms.Button();
            lblConfirmPassword = new System.Windows.Forms.Label();
            txtConfirmPassword = new System.Windows.Forms.TextBox();
            btnShowConfirmPassword = new System.Windows.Forms.Button();
            btnReset = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
            lblTitle.Location = new System.Drawing.Point(120, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(170, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reset Password";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblUsername.Location = new System.Drawing.Point(30, 60);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(71, 19);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtUsername.Location = new System.Drawing.Point(30, 82);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(350, 27);
            txtUsername.TabIndex = 2;
            // 
            // lblNoTelp
            // 
            lblNoTelp.AutoSize = true;
            lblNoTelp.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNoTelp.Location = new System.Drawing.Point(30, 118);
            lblNoTelp.Name = "lblNoTelp";
            lblNoTelp.Size = new System.Drawing.Size(140, 19);
            lblNoTelp.TabIndex = 3;
            lblNoTelp.Text = "No. Telp (Verifikasi)";
            // 
            // txtNoTelp
            // 
            txtNoTelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNoTelp.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtNoTelp.Location = new System.Drawing.Point(30, 140);
            txtNoTelp.MaxLength = 15;
            txtNoTelp.Name = "txtNoTelp";
            txtNoTelp.Size = new System.Drawing.Size(350, 27);
            txtNoTelp.TabIndex = 4;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNewPassword.Location = new System.Drawing.Point(30, 178);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new System.Drawing.Size(100, 19);
            lblNewPassword.TabIndex = 5;
            lblNewPassword.Text = "Password Baru";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtNewPassword.Location = new System.Drawing.Point(30, 200);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new System.Drawing.Size(295, 27);
            txtNewPassword.TabIndex = 6;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // btnShowNewPassword
            // 
            btnShowNewPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
            btnShowNewPassword.Location = new System.Drawing.Point(330, 200);
            btnShowNewPassword.Name = "btnShowNewPassword";
            btnShowNewPassword.Size = new System.Drawing.Size(50, 27);
            btnShowNewPassword.TabIndex = 7;
            btnShowNewPassword.Text = "Show";
            btnShowNewPassword.Click += btnShowNewPassword_Click;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblConfirmPassword.Location = new System.Drawing.Point(30, 238);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new System.Drawing.Size(140, 19);
            lblConfirmPassword.TabIndex = 8;
            lblConfirmPassword.Text = "Konfirmasi Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtConfirmPassword.Location = new System.Drawing.Point(30, 260);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new System.Drawing.Size(295, 27);
            txtConfirmPassword.TabIndex = 9;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // btnShowConfirmPassword
            // 
            btnShowConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
            btnShowConfirmPassword.Location = new System.Drawing.Point(330, 260);
            btnShowConfirmPassword.Name = "btnShowConfirmPassword";
            btnShowConfirmPassword.Size = new System.Drawing.Size(50, 27);
            btnShowConfirmPassword.TabIndex = 10;
            btnShowConfirmPassword.Text = "Show";
            btnShowConfirmPassword.Click += btnShowConfirmPassword_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReset.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnReset.ForeColor = System.Drawing.Color.White;
            btnReset.Location = new System.Drawing.Point(30, 310);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(350, 40);
            btnReset.TabIndex = 11;
            btnReset.Text = "RESET PASSWORD";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += BtnReset_Click;
            // 
            // FormLupaPassword
            // 
            BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            ClientSize = new System.Drawing.Size(410, 375);
            Controls.Add(lblTitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblNoTelp);
            Controls.Add(txtNoTelp);
            Controls.Add(lblNewPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(btnShowNewPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtConfirmPassword);
            Controls.Add(btnShowConfirmPassword);
            Controls.Add(btnReset);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLupaPassword";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Lupa Password";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblNoTelp;
        private System.Windows.Forms.TextBox txtNoTelp;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnShowNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnShowConfirmPassword;
        private System.Windows.Forms.Button btnReset;
    }
}
