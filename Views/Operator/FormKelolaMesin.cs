using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;

namespace Millio.Views.Operator
{
    public partial class FormKelolaMesin : Form
    {
        private User _currentUser;
        private MesinController _controller;

        public FormKelolaMesin(User user)
        {
            _currentUser = user;
            _controller = new MesinController();
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgvMesin.DataSource = null;
            dgvMesin.DataSource = _controller.GetByOperator(_currentUser.IdUser);
        }

        private void dgvMesin_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMesin.SelectedRows.Count == 0) return;
            var m = (Mesin)dgvMesin.SelectedRows[0].DataBoundItem;
            txtNama.Text = m.NamaMesin;
            txtKapasitas.Text = m.KapasitasKg.ToString();
            cmbStatus.SelectedItem = m.Status;
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama mesin harus diisi!"); return; }
            int kapasitas;
            if (!int.TryParse(txtKapasitas.Text, out kapasitas) || kapasitas <= 0) { MessageBox.Show("Kapasitas harus angka lebih dari 0!"); return; }

            var m = new Mesin
            {
                OperatorId = _currentUser.IdUser,
                NamaMesin = txtNama.Text.Trim(),
                KapasitasKg = kapasitas,
                Status = cmbStatus.SelectedItem.ToString()
            };
            if (_controller.Create(m)) { ClearInput(); LoadData(); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMesin.SelectedRows.Count == 0) return;
            if (string.IsNullOrWhiteSpace(txtNama.Text)) { MessageBox.Show("Nama mesin harus diisi!"); return; }
            int kapasitas;
            if (!int.TryParse(txtKapasitas.Text, out kapasitas) || kapasitas <= 0) { MessageBox.Show("Kapasitas harus angka lebih dari 0!"); return; }

            var m = (Mesin)dgvMesin.SelectedRows[0].DataBoundItem;
            m.NamaMesin = txtNama.Text.Trim();
            m.KapasitasKg = kapasitas;
            m.Status = cmbStatus.SelectedItem.ToString();
            _controller.Update(m); LoadData();
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (dgvMesin.SelectedRows.Count == 0) return;
            var m = (Mesin)dgvMesin.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show($"Hapus mesin '{m.NamaMesin}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { _controller.Delete(m.IdMesin); ClearInput(); LoadData(); }
        }

        private void ClearInput()
        {
            txtNama.Clear();
            txtKapasitas.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
