namespace Millio.Views
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblKonfirmasi = new System.Windows.Forms.Label();
            this.txtKonfirmasi = new System.Windows.Forms.TextBox();
            this.lblTelp = new System.Windows.Forms.Label();
            this.txtTelp = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Registrasi Operator";
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.lblUsername.Location = new System.Drawing.Point(30, 75);
            this.lblUsername.Text = "Username";
            // txtUsername
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.Location = new System.Drawing.Point(30, 98);
            this.txtUsername.Size = new System.Drawing.Size(380, 32);
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblNama
            this.lblNama.AutoSize = true;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNama.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.lblNama.Location = new System.Drawing.Point(30, 140);
            this.lblNama.Text = "Nama Lengkap";
            // txtNama
            this.txtNama.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNama.Location = new System.Drawing.Point(30, 163);
            this.txtNama.Size = new System.Drawing.Size(380, 32);
            this.txtNama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.lblPassword.Location = new System.Drawing.Point(30, 205);
            this.lblPassword.Text = "Password";
            // txtPassword
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(30, 228);
            this.txtPassword.Size = new System.Drawing.Size(380, 32);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;
            // lblKonfirmasi
            this.lblKonfirmasi.AutoSize = true;
            this.lblKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.lblKonfirmasi.Location = new System.Drawing.Point(30, 270);
            this.lblKonfirmasi.Text = "Konfirmasi Password";
            // txtKonfirmasi
            this.txtKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKonfirmasi.Location = new System.Drawing.Point(30, 293);
            this.txtKonfirmasi.Size = new System.Drawing.Size(380, 32);
            this.txtKonfirmasi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKonfirmasi.UseSystemPasswordChar = true;
            // lblTelp
            this.lblTelp.AutoSize = true;
            this.lblTelp.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTelp.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.lblTelp.Location = new System.Drawing.Point(30, 335);
            this.lblTelp.Text = "No. Telp";
            // txtTelp
            this.txtTelp.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTelp.Location = new System.Drawing.Point(30, 358);
            this.txtTelp.Size = new System.Drawing.Size(380, 32);
            this.txtTelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // btnRegister
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(30, 405);
            this.btnRegister.Size = new System.Drawing.Size(380, 42);
            this.btnRegister.Text = "DAFTAR";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            // FormRegister
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.ClientSize = new System.Drawing.Size(440, 470);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblKonfirmasi);
            this.Controls.Add(this.txtKonfirmasi);
            this.Controls.Add(this.lblTelp);
            this.Controls.Add(this.txtTelp);
            this.Controls.Add(this.btnRegister);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Millio - Registrasi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblKonfirmasi;
        private System.Windows.Forms.TextBox txtKonfirmasi;
        private System.Windows.Forms.Label lblTelp;
        private System.Windows.Forms.TextBox txtTelp;
        private System.Windows.Forms.Button btnRegister;
    }
}
