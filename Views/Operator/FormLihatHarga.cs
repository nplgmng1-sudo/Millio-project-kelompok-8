using System;
using System.Windows.Forms;
using Millio.Controllers;

namespace Millio.Views.Operator
{
    public partial class FormLihatHarga : Form
    {
        private KomoditasController _controller;

        public FormLihatHarga()
        {
            _controller = new KomoditasController();
            InitializeComponent();
            dgvHarga.DataSource = _controller.GetAll();
        }
    }
}
