using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Admin
{
    public partial class FormKelolaKomoditas : Form

    {
        private KomoditasController _controller;

        public FormKelolaKomoditas()
        {
            _controller = new KomoditasController();
            InitializeComponent();
            LoadData();
        }


        private void LoadData()
        {
            dgvKomoditas.DataSource = null;
            dgvKomoditas.DataSource = _controller.GetAll();
        }


        private void dgvKomoditas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKomoditas.SelectedRows.Count == 0) return;
            var k = (Komoditas)dgvKomoditas.SelectedRows[0].DataBoundItem;
            txtNama.Text = k.NamaKomoditas;
            txtSatuan.Text = k.Satuan;
            txtHarga.Text = k.HargaPerKg.ToString();
            txtBiayaGiling.Text = k.BiayaGilingPerKg.ToString();
        }


        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            var k = new Komoditas { NamaKomoditas = txtNama.Text.Trim(), Satuan = txtSatuan.Text.Trim(), HargaPerKg = decimal.Parse(txtHarga.Text), BiayaGilingPerKg = decimal.Parse(txtBiayaGiling.Text) };
            if (_controller.Create(k)) { ClearInput(); LoadData(); }
        }


        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvKomoditas.SelectedRows.Count == 0 || !ValidateInput()) return;
            var k = (Komoditas)dgvKomoditas.SelectedRows[0].DataBoundItem;
            k.NamaKomoditas = txtNama.Text.Trim(); k.Satuan = txtSatuan.Text.Trim();
            k.HargaPerKg = decimal.Parse(txtHarga.Text); k.BiayaGilingPerKg = decimal.Parse(txtBiayaGiling.Text);
            if (_controller.Update(k)) LoadData();
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvKomoditas.SelectedRows.Count == 0) return;
            var k = (Komoditas)dgvKomoditas.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show($"Hapus komoditas '{k.NamaKomoditas}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { _controller.Delete(k.IdKomoditas); ClearInput(); LoadData(); }
        }


        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama harus diisi!"); return false; }
            decimal h, b;
            if (!decimal.TryParse(txtHarga.Text, out h) || !decimal.TryParse(txtBiayaGiling.Text, out b)) { MessageBox.Show("Harga harus angka!"); return false; }
            if (h < 0) { MessageBox.Show("Harga per Kg tidak boleh negatif!"); return false; }
            if (b < 0) { MessageBox.Show("Biaya Giling per Kg tidak boleh negatif!"); return false; }
            return true;
        }

        private void ClearInput() { txtNama.Clear(); txtSatuan.Text = "kg"; txtHarga.Clear(); txtBiayaGiling.Clear(); }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void FormKelolaKomoditas_Load(object sender, EventArgs e)
        {

        }
    }
}
