using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Admin
{
    public partial class FormTambahEditUser : Form
    {
        private readonly UserController _controller;
        private readonly User _editUser;

        public FormTambahEditUser(User editUser = null)
        {
            InitializeComponent();
            _controller = new UserController();
            _editUser = editUser;

            if (_editUser != null)
            {
                this.Text = "Edit User";
                txtUsername.Text = _editUser.Username;
                txtUsername.Enabled = true;
                txtNama.Text = _editUser.NamaLengkap;
                cmbRole.SelectedItem = _editUser.Role;
                txtTelp.Text = _editUser.NoTelp;
                txtPassword.Visible = false;
            }
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtNama.Text) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Lengkapi data yang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelp.Text))
            {
                MessageBox.Show("No. Telp wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTelp.Text.Trim(), @"^\d+$"))
            {
                MessageBox.Show("No. Telp hanya boleh berisi angka!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newUsername = txtUsername.Text.Trim();

            if (_editUser == null)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Password wajib diisi untuk user baru.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existing = _controller.GetByUsername(newUsername);
                if (existing != null)
                {
                    MessageBox.Show("Username telah digunakan! Silakan gunakan username lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = new User
                {
                    Username = newUsername,
                    NamaLengkap = txtNama.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    NoTelp = txtTelp.Text.Trim()
                };

                if (_controller.Create(user, txtPassword.Text))
                    this.DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("Gagal menyimpan user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (newUsername != _editUser.Username)
                {
                    var existing = _controller.GetByUsername(newUsername);
                    if (existing != null)
                    {
                        MessageBox.Show("Username telah digunakan! Silakan gunakan username lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                _editUser.Username = newUsername;
                _editUser.NamaLengkap = txtNama.Text.Trim();
                _editUser.Role = cmbRole.SelectedItem.ToString();
                _editUser.NoTelp = txtTelp.Text.Trim();

                if (_controller.Update(_editUser))
                    this.DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("Gagal mengupdate user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
