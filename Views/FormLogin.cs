using System;
using System.Windows.Forms;
using Millio.Controllers;

namespace Millio.Views
{
    public partial class FormLogin : Form
    {
        private AuthController _authController;
        private bool _dbConnected = false;

        public FormLogin()
        {
            InitializeComponent();
            _authController = new AuthController();
            try { _authController.InitializeSystem(); _dbConnected = true; }
            catch (Exception ex) { MessageBox.Show("Gagal koneksi ke database.\nPastikan PostgreSQL sudah berjalan dan database 'Millio' sudah dibuat.\n\nDetail: " + ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) BtnLogin_Click(sender, e); }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!_dbConnected) { MessageBox.Show("Tidak dapat login karena database belum terhubung.\nPastikan PostgreSQL sudah berjalan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) { MessageBox.Show("Username dan password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (password.Length < 8) { MessageBox.Show("Password minimal 8 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var user = _authController.Login(username, password);
                if (user != null) { this.Hide(); txtPassword.Clear(); Form dashboard = user.Role == "Admin" ? (Form)new FormDashboardAdmin(user) : new FormDashboardOperator(user); dashboard.FormClosed += (s, args) => this.Show(); dashboard.Show(); }
                else MessageBox.Show("Username atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnShowPassword_Click(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar; btnShowPassword.Text = txtPassword.UseSystemPasswordChar ? "Show" : "Hide"; }
        private void lnkLupaPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { using (var form = new FormLupaPassword()) form.ShowDialog(); }
        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { using (var form = new FormRegister()) form.ShowDialog(); }
    }
}
