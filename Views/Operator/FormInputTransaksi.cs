using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Operator
{
    public partial class FormInputTransaksi : Form
    {
        private User _currentUser;
        private KomoditasController _komoditasController;
        private PelangganController _pelangganController;
        private MesinController _mesinController;
        private TransaksiController _transaksiController;
        private Komoditas _selectedKomoditas;

        public FormInputTransaksi(User user)
        {
            _currentUser = user;
            _komoditasController = new KomoditasController();
            _pelangganController = new PelangganController();
            _mesinController = new MesinController();
            _transaksiController = new TransaksiController();
            InitializeComponent();
            LoadComboBoxes();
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

        private void cmbKomoditas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKomoditas.SelectedItem == null) return;
            _selectedKomoditas = (Komoditas)cmbKomoditas.SelectedItem;
            lblHargaPasar.Text = $"Harga Pasar: Rp {_selectedKomoditas.HargaPerKg:N0} /kg";
            lblBiayaGiling.Text = $"Biaya Giling/Kg: Rp {_selectedKomoditas.BiayaGilingPerKg:N0}";
            HitungTotal();
        }

        private void txtBerat_TextChanged(object sender, EventArgs e) => HitungTotal();

        private void HitungTotal()
        {
            decimal berat;
            if (_selectedKomoditas != null && decimal.TryParse(txtBerat.Text, out berat))
                lblTotalBiaya.Text = $"TOTAL BIAYA: Rp {_transaksiController.HitungTotalBiaya(berat, _selectedKomoditas.BiayaGilingPerKg):N0}";
            else
                lblTotalBiaya.Text = "TOTAL BIAYA: Rp 0";
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (_selectedKomoditas == null) { MessageBox.Show("Pilih komoditas!"); return; }
            if (cmbPelanggan.SelectedItem == null) { MessageBox.Show("Pilih pelanggan!"); return; }
            if (cmbMesin.SelectedItem == null) { MessageBox.Show("Pilih mesin!"); return; }
            decimal berat;
            if (!decimal.TryParse(txtBerat.Text, out berat) || berat <= 0) { MessageBox.Show("Berat harus > 0!"); return; }

            var pelanggan = (Pelanggan)cmbPelanggan.SelectedItem;
            var mesin = (Mesin)cmbMesin.SelectedItem;
            decimal totalBiaya = _transaksiController.HitungTotalBiaya(berat, _selectedKomoditas.BiayaGilingPerKg);

            var trx = new Transaksi
            {
                OperatorId = _currentUser.IdUser,
                PelangganId = pelanggan.IdPelanggan,
                KomoditasId = _selectedKomoditas.IdKomoditas,
                MesinId = mesin.IdMesin,
                BeratKg = berat,
                TotalBiaya = totalBiaya,
                Keterangan = txtKeterangan.Text.Trim()
            };

            if (_transaksiController.Create(trx))
            {
                MessageBox.Show($"Transaksi berhasil!\nTotal: Rp {totalBiaya:N0}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBerat.Clear(); txtKeterangan.Clear();
            }
            else MessageBox.Show("Gagal menyimpan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
