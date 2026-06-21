using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Operator
{
    public partial class FormEditTransaksi : Form
    {
        private User _currentUser;
        private Transaksi _transaksi;
        private KomoditasController _komoditasController;
        private PelangganController _pelangganController;
        private MesinController _mesinController;
        private TransaksiController _transaksiController;
        private Komoditas _selectedKomoditas;

        public FormEditTransaksi(User user, Transaksi trx)
        {
            _currentUser = user;
            _transaksi = trx;
            _komoditasController = new KomoditasController();
            _pelangganController = new PelangganController();
            _mesinController = new MesinController();
            _transaksiController = new TransaksiController();
            InitializeComponent();
            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            cmbKomoditas.DataSource = _komoditasController.GetAll();
            cmbKomoditas.DisplayMember = "NamaKomoditas";
            cmbKomoditas.ValueMember = "IdKomoditas";
            cmbPelanggan.DataSource = _pelangganController.GetByOperator(_currentUser.IdUser);
            cmbPelanggan.DisplayMember = "Nama";
            cmbPelanggan.ValueMember = "IdPelanggan";
            cmbMesin.DataSource = _mesinController.GetActiveByOperator(_currentUser.IdUser);
            cmbMesin.DisplayMember = "NamaMesin";
            cmbMesin.ValueMember = "IdMesin";
        }

        private void LoadData()
        {
            cmbKomoditas.SelectedValue = _transaksi.KomoditasId;
            cmbPelanggan.SelectedValue = _transaksi.PelangganId;
            cmbMesin.SelectedValue = _transaksi.MesinId;
            txtBerat.Text = _transaksi.BeratKg.ToString();
            txtKeterangan.Text = _transaksi.Keterangan;
        }

        private void cmbKomoditas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKomoditas.SelectedItem == null) return;
            _selectedKomoditas = (Komoditas)cmbKomoditas.SelectedItem;
            HitungTotal();
        }

        private void txtBerat_TextChanged(object sender, EventArgs e) => HitungTotal();

        private void HitungTotal()
        {
            decimal berat;
            if (_selectedKomoditas != null && decimal.TryParse(txtBerat.Text, out berat))
                lblTotalBiaya.Text = $"Total: Rp {(berat * _selectedKomoditas.BiayaGilingPerKg):N0}";
            else
                lblTotalBiaya.Text = "Total: Rp 0";
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (cmbKomoditas.SelectedItem == null) { MessageBox.Show("Pilih komoditas!"); return; }
            if (cmbPelanggan.SelectedItem == null) { MessageBox.Show("Pilih pelanggan!"); return; }
            if (cmbMesin.SelectedItem == null) { MessageBox.Show("Pilih mesin!"); return; }
            decimal berat;
            if (!decimal.TryParse(txtBerat.Text, out berat) || berat <= 0) { MessageBox.Show("Berat harus > 0!"); return; }

            var pelanggan = (Pelanggan)cmbPelanggan.SelectedItem;
            var mesin = (Mesin)cmbMesin.SelectedItem;
            _selectedKomoditas = (Komoditas)cmbKomoditas.SelectedItem;

            _transaksi.PelangganId = pelanggan.IdPelanggan;
            _transaksi.KomoditasId = _selectedKomoditas.IdKomoditas;
            _transaksi.MesinId = mesin.IdMesin;
            _transaksi.BeratKg = berat;
            _transaksi.TotalBiaya = berat * _selectedKomoditas.BiayaGilingPerKg;
            _transaksi.Keterangan = txtKeterangan.Text.Trim();

            if (_transaksiController.Update(_transaksi))
                this.DialogResult = DialogResult.OK;
            else
                MessageBox.Show("Gagal mengupdate transaksi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
