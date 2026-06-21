using System;
using System.Windows.Forms;
using Millio.Controllers;

namespace Millio.Views
{
    public partial class FormLupaPassword : Form
    {
        private UserController _controller;

        public FormLupaPassword()
        {
            InitializeComponent();
            _controller = new UserController();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string noTelp = txtNoTelp.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username)) { MessageBox.Show("Username harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(noTelp)) { MessageBox.Show("No. Telp harus diisi untuk verifikasi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8) { MessageBox.Show("Password baru harus diisi dan minimal 8 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (newPassword != confirmPassword) { MessageBox.Show("Password baru dan konfirmasi tidak sama!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                var user = _controller.GetByUsername(username);
                if (user == null) { MessageBox.Show("Username tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (user.NoTelp != noTelp) { MessageBox.Show("No. Telp tidak cocok dengan data user!", "Verifikasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (_controller.ResetPassword(user.IdUser, newPassword)) { MessageBox.Show("Password berhasil direset!\nSilakan login dengan password baru.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else MessageBox.Show("Gagal mereset password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnShowNewPassword_Click(object sender, EventArgs e) { txtNewPassword.UseSystemPasswordChar = !txtNewPassword.UseSystemPasswordChar; btnShowNewPassword.Text = txtNewPassword.UseSystemPasswordChar ? "Show" : "Hide"; }
        private void btnShowConfirmPassword_Click(object sender, EventArgs e) { txtConfirmPassword.UseSystemPasswordChar = !txtConfirmPassword.UseSystemPasswordChar; btnShowConfirmPassword.Text = txtConfirmPassword.UseSystemPasswordChar ? "Show" : "Hide"; }
    }
}
