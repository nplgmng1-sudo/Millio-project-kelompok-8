using System;
using System.Drawing;
using System.Windows.Forms;
using Millio.Controllers;
using Millio.Models;
using Millio.Views.Admin;

namespace Millio.Views
{
    public partial class FormDashboardAdmin : Form
    {
        private User _currentUser;
        private UserController _userController;
        private TransaksiController _transaksiController;

        public FormDashboardAdmin(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _userController = new UserController();
            _transaksiController = new TransaksiController();
            lblWelcome.Text = $"Selamat datang, {_currentUser.NamaLengkap} (Admin)";
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                lblJumlahOperator.Text = $"Operator Terdaftar: {_userController.GetOperatorCount()}";
                lblJumlahTransaksi.Text = $"Total Transaksi: {_transaksiController.GetTotalCount()}";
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

        private void btnKelolaUser_Click(object sender, EventArgs e)
        {
            ShowContent(new FormKelolaUser());
        }

        private void btnKelolaKomoditas_Click(object sender, EventArgs e)
        {
            ShowContent(new FormKelolaKomoditas());
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            ShowContent(new FormLaporanAdmin());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            var login = new FormLogin();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox6_Click(object sender, EventArgs e) { }
        private void lblJumlahOperator_Click(object sender, EventArgs e) { }
    }
}