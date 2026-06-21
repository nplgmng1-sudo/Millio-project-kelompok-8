using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;
using Npgsql;

namespace Millio.Views.Admin
{
    public partial class FormKelolaUser : Form
    {
        private UserController _controller;

        public FormKelolaUser()
        {
            _controller = new UserController();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = _controller.GetAll();
            if (dgvUsers.Columns.Contains("PasswordHash"))
                dgvUsers.Columns["PasswordHash"].Visible = false;
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            using (var form = new FormTambahEditUser())
                if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            var user = (User)dgvUsers.SelectedRows[0].DataBoundItem;
            using (var form = new FormTambahEditUser(user))
                if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            var user = (User)dgvUsers.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show($"Hapus user '{user.Username}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { _controller.Delete(user.IdUser); LoadData(); }
                catch (NpgsqlException ex) when (ex.Message.Contains("foreign key"))
                {
                    MessageBox.Show("User tidak bisa dihapus karena masih memiliki data transaksi, pelanggan, atau mesin terkait.", "Gagal Hapus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) return;
            var user = (User)dgvUsers.SelectedRows[0].DataBoundItem;
            string newPass = Microsoft.VisualBasic.Interaction.InputBox($"Masukkan password baru untuk '{user.Username}':\n(minimal 8 karakter)", "Reset Password", "");
            if (string.IsNullOrEmpty(newPass)) return;
            if (newPass.Length < 8)
            {
                MessageBox.Show("Password minimal 8 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _controller.ResetPassword(user.IdUser, newPass);
            MessageBox.Show("Password berhasil direset!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
