using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Operator
{
    public partial class FormKelolaPelanggan : Form
    {
        private User _currentUser;
        private PelangganController _controller;

        public FormKelolaPelanggan(User user)
        {
            _currentUser = user;
            _controller = new PelangganController();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvPelanggan.DataSource = null;
            dgvPelanggan.DataSource = _controller.GetByOperator(_currentUser.IdUser);
        }

        private void dgvPelanggan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPelanggan.SelectedRows.Count == 0) return;
            var p = (Pelanggan)dgvPelanggan.SelectedRows[0].DataBoundItem;
            txtNama.Text = p.Nama;
            txtTelp.Text = p.NoTelp;
            txtAlamat.Text = p.Alamat;
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama harus diisi!"); return; }
            if (string.IsNullOrWhiteSpace(txtTelp.Text)) { MessageBox.Show("No. Telp harus diisi!"); return; }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTelp.Text.Trim(), @"^\d+$")) { MessageBox.Show("No. Telp hanya boleh berisi angka!"); return; }
            if (string.IsNullOrWhiteSpace(txtAlamat.Text)) { MessageBox.Show("Alamat harus diisi!"); return; }
            var p = new Pelanggan { Nama = txtNama.Text.Trim(), NoTelp = txtTelp.Text.Trim(), Alamat = txtAlamat.Text.Trim(), OperatorId = _currentUser.IdUser };
            if (_controller.Create(p)) { txtNama.Clear(); txtTelp.Clear(); txtAlamat.Clear(); LoadData(); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPelanggan.SelectedRows.Count == 0) return;
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama harus diisi!"); return; }
            if (string.IsNullOrWhiteSpace(txtTelp.Text)) { MessageBox.Show("No. Telp harus diisi!"); return; }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTelp.Text.Trim(), @"^\d+$")) { MessageBox.Show("No. Telp hanya boleh berisi angka!"); return; }
            if (string.IsNullOrWhiteSpace(txtAlamat.Text)) { MessageBox.Show("Alamat harus diisi!"); return; }
            var p = (Pelanggan)dgvPelanggan.SelectedRows[0].DataBoundItem;
            p.Nama = txtNama.Text.Trim();
            p.NoTelp = txtTelp.Text.Trim();
            p.Alamat = txtAlamat.Text.Trim();
            _controller.Update(p); LoadData();
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvPelanggan.SelectedRows.Count == 0) return;
            var p = (Pelanggan)dgvPelanggan.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show($"Hapus '{p.Nama}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { _controller.Delete(p.IdPelanggan); txtNama.Clear(); txtTelp.Clear(); txtAlamat.Clear(); LoadData(); }
        }
    }
}
