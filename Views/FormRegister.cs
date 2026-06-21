using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views
{
    public partial class FormRegister : Form
    {
        private UserController _controller;

        public FormRegister()
        {
            InitializeComponent();
            _controller = new UserController();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Username dan Nama harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Password harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (txtPassword.Text != txtKonfirmasi.Text) { MessageBox.Show("Password dan konfirmasi tidak sama!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(txtTelp.Text) || !System.Text.RegularExpressions.Regex.IsMatch(txtTelp.Text.Trim(), @"^\d+$")) { MessageBox.Show("No. Telp harus diisi dan hanya berisi angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                if (_controller.Create(new User { Username = txtUsername.Text.Trim(), NamaLengkap = txtNama.Text.Trim(), Role = "Operator", NoTelp = txtTelp.Text.Trim() }, txtPassword.Text)) { MessageBox.Show("Registrasi berhasil! Silakan login.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else MessageBox.Show("Gagal registrasi! Username mungkin sudah digunakan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
