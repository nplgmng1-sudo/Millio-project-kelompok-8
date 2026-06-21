using System;
using System.Data;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Operator
{
    public partial class FormLaporanOperator : Form
    {
        private User _currentUser;
        private TransaksiController _controller;
        private System.Collections.Generic.List<Transaksi> _list;

        public FormLaporanOperator(User user)
        {
            _currentUser = user;
            _controller = new TransaksiController();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _list = _controller.GetByOperator(_currentUser.IdUser);

            var table = new DataTable();
            table.Columns.Add("Id Transaksi", typeof(int));
            table.Columns.Add("Pelanggan");
            table.Columns.Add("Komoditas");
            table.Columns.Add("Mesin");
            table.Columns.Add("Berat (Kg)", typeof(decimal));
            table.Columns.Add("Total Biaya", typeof(decimal));
            table.Columns.Add("Tanggal");

            foreach (var t in _list)
            {
                table.Rows.Add(
                    t.IdTransaksi,
                    t.NamaPelanggan,
                    t.NamaKomoditas,
                    t.NamaMesin,
                    t.BeratKg,
                    t.TotalBiaya,
                    t.TanggalTransaksi.ToString("dd/MM/yyyy HH:mm")
                );
            }

            dgvRiwayat.DataSource = table;

            int totalCount = _controller.GetCountByOperator(_currentUser.IdUser);
            decimal totalNilai = 0;
            foreach (var t in _list) totalNilai += t.TotalBiaya;
            lblInfo.Text = $"Total Transaksi: {totalCount} | Total Pendapatan: Rp {totalNilai:N0}";
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { MessageBox.Show("Pilih transaksi yang ingin dihapus!"); return; }
            int idTransaksi = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["Id Transaksi"].Value);
            if (MessageBox.Show("Hapus transaksi ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_controller.Delete(idTransaksi)) LoadData();
                else MessageBox.Show("Gagal menghapus transaksi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRiwayat.SelectedRows.Count == 0) { MessageBox.Show("Pilih transaksi yang ingin diedit!"); return; }
            int idTransaksi = Convert.ToInt32(dgvRiwayat.SelectedRows[0].Cells["Id Transaksi"].Value);
            var trx = _list.Find(t => t.IdTransaksi == idTransaksi);
            if (trx == null) return;

            using (var form = new FormEditTransaksi(_currentUser, trx))
            {
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            }
        }


    }
}
