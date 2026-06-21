using System;
using System.Data;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;
using Millio.Views.Operator;

namespace Millio.Views.Admin
{
    public partial class FormLaporanAdmin : Form
    {
        private TransaksiController _controller;
        private System.Collections.Generic.List<Transaksi> _list;

        public FormLaporanAdmin()
        {
            _controller = new TransaksiController();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _list = _controller.GetAll3Months();

            var table = new DataTable();
            table.Columns.Add("Id Transaksi", typeof(int));
            table.Columns.Add("Operator");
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
                    t.NamaOperator,
                    t.NamaPelanggan,
                    t.NamaKomoditas,
                    t.NamaMesin,
                    t.BeratKg,
                    t.TotalBiaya,
                    t.TanggalTransaksi.ToString("dd/MM/yyyy HH:mm")
                );
            }

            dgvLaporan.DataSource = table;

            decimal total = 0;
            foreach (var t in _list) total += t.TotalBiaya;
            lblInfo.Text = $"Jumlah Transaksi: {_list.Count} | Total Nilai: Rp {total:N0}";
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvLaporan.SelectedRows.Count == 0) { MessageBox.Show("Pilih transaksi yang ingin diedit!"); return; }
            int idTransaksi = Convert.ToInt32(dgvLaporan.SelectedRows[0].Cells["Id Transaksi"].Value);
            var trx = _list.Find(t => t.IdTransaksi == idTransaksi);
            if (trx == null) return;

            // Admin perlu User object untuk load combo, gunakan OperatorId dari transaksi
            var fakeUser = new User { IdUser = trx.OperatorId };
            using (var form = new FormEditTransaksi(fakeUser, trx))
            {
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvLaporan.SelectedRows.Count == 0) { MessageBox.Show("Pilih transaksi yang ingin dihapus!"); return; }
            int idTransaksi = Convert.ToInt32(dgvLaporan.SelectedRows[0].Cells["Id Transaksi"].Value);
            if (MessageBox.Show("Hapus transaksi ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_controller.Delete(idTransaksi)) LoadData();
                else MessageBox.Show("Gagal menghapus transaksi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
