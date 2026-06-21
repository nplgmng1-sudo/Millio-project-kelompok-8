using System;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;
using Millio.Views.Operator;

namespace Millio.Views
{
    public partial class FormDashboardOperator : Form
    {
        private User _currentUser;
        private TransaksiController _transaksiController;
        private PelangganController _pelangganController;

        public FormDashboardOperator(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _transaksiController = new TransaksiController();
            _pelangganController = new PelangganController();
            lblWelcome.Text = $"Selamat datang, {_currentUser.NamaLengkap}";
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                lblTransaksiHariIni.Text = $"Transaksi Hari Ini: {_transaksiController.GetTodayCountByOperator(_currentUser.IdUser)}";
                lblJumlahPelanggan.Text = $"Pelanggan Terdaftar: {_pelangganController.GetCountByOperator(_currentUser.IdUser)}";
            }
            catch { }
        }

        private void ShowContent(Form form)
        {
            panelDashboard.Visible = false;
            panelContent.Visible = true;
            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            panelContent.Visible = false;
            panelContent.Controls.Clear();
            panelDashboard.Visible = true;
            LoadDashboard();
        }

        private void btnInputTransaksi_Click(object sender, EventArgs e)
        {
            ShowContent(new FormInputTransaksi(_currentUser));
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            ShowContent(new FormLaporanOperator(_currentUser));
        }

        private void btnKelolaMesin_Click(object sender, EventArgs e)
        {
            ShowContent(new FormKelolaMesin(_currentUser));
        }

        private void btnKelolaPelanggan_Click(object sender, EventArgs e)
        {
            ShowContent(new FormKelolaPelanggan(_currentUser));
        }

        private void btnLihatHarga_Click(object sender, EventArgs e)
        {
            ShowContent(new FormLihatHarga());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            var login = new FormLogin();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }

        private void lblMenu_Click(object sender, EventArgs e) { }
    }
}