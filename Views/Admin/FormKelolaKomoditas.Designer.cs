namespace Millio.Views.Admin
{
    partial class FormKelolaKomoditas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblSatuan;
        private System.Windows.Forms.Label lblHarga;
        private System.Windows.Forms.Label lblBiaya;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtSatuan;
        private System.Windows.Forms.TextBox txtHarga;
        private System.Windows.Forms.TextBox txtBiayaGiling;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvKomoditas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblNama = new System.Windows.Forms.Label();
            lblSatuan = new System.Windows.Forms.Label();
            lblHarga = new System.Windows.Forms.Label();
            lblBiaya = new System.Windows.Forms.Label();
            txtNama = new System.Windows.Forms.TextBox();
            txtSatuan = new System.Windows.Forms.TextBox();
            txtHarga = new System.Windows.Forms.TextBox();
            txtBiayaGiling = new System.Windows.Forms.TextBox();
            btnTambah = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();
            dgvKomoditas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKomoditas).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(315, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kelola Komoditas dan Biaya Giling";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new System.Drawing.Point(23, 74);
            lblNama.Name = "lblNama";
            lblNama.Size = new System.Drawing.Size(102, 15);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama Komoditas:";
            // 
            // lblSatuan
            // 
            lblSatuan.AutoSize = true;
            lblSatuan.Location = new System.Drawing.Point(23, 109);
            lblSatuan.Name = "lblSatuan";
            lblSatuan.Size = new System.Drawing.Size(46, 15);
            lblSatuan.TabIndex = 3;
            lblSatuan.Text = "Satuan:";
            // 
            // lblHarga
            // 
            lblHarga.AutoSize = true;
            lblHarga.Location = new System.Drawing.Point(23, 144);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new System.Drawing.Size(79, 15);
            lblHarga.TabIndex = 5;
            lblHarga.Text = "Harga Per Kg:";
            // 
            // lblBiaya
            // 
            lblBiaya.AutoSize = true;
            lblBiaya.Location = new System.Drawing.Point(23, 179);
            lblBiaya.Name = "lblBiaya";
            lblBiaya.Size = new System.Drawing.Size(91, 15);
            lblBiaya.TabIndex = 7;
            lblBiaya.Text = "Biaya Giling/Kg:";
            // 
            // txtNama
            // 
            txtNama.Location = new System.Drawing.Point(173, 71);
            txtNama.Name = "txtNama";
            txtNama.Size = new System.Drawing.Size(343, 23);
            txtNama.TabIndex = 2;
            // 
            // txtSatuan
            // 
            txtSatuan.Location = new System.Drawing.Point(173, 106);
            txtSatuan.Name = "txtSatuan";
            txtSatuan.Size = new System.Drawing.Size(343, 23);
            txtSatuan.TabIndex = 4;
            txtSatuan.Text = "kg";
            // 
            // txtHarga
            // 
            txtHarga.Location = new System.Drawing.Point(173, 141);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new System.Drawing.Size(343, 23);
            txtHarga.TabIndex = 6;
            // 
            // txtBiayaGiling
            // 
            txtBiayaGiling.Location = new System.Drawing.Point(173, 176);
            txtBiayaGiling.Name = "txtBiayaGiling";
            txtBiayaGiling.Size = new System.Drawing.Size(343, 23);
            txtBiayaGiling.TabIndex = 8;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = System.Drawing.Color.DarkGreen;
            btnTambah.ForeColor = System.Drawing.Color.White;
            btnTambah.Location = new System.Drawing.Point(173, 214);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new System.Drawing.Size(110, 35);
            btnTambah.TabIndex = 9;
            btnTambah.Text = "+ Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += BtnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(288, 214);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(110, 35);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = System.Drawing.Color.IndianRed;
            btnHapus.ForeColor = System.Drawing.Color.White;
            btnHapus.Location = new System.Drawing.Point(406, 214);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(110, 35);
            btnHapus.TabIndex = 11;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            // 
            // dgvKomoditas
            // 
            dgvKomoditas.AllowUserToAddRows = false;
            dgvKomoditas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvKomoditas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvKomoditas.Location = new System.Drawing.Point(20, 270);
            dgvKomoditas.Name = "dgvKomoditas";
            dgvKomoditas.ReadOnly = true;
            dgvKomoditas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvKomoditas.Size = new System.Drawing.Size(1160, 368);
            dgvKomoditas.TabIndex = 12;
            dgvKomoditas.SelectionChanged += dgvKomoditas_SelectionChanged;
            // 
            // FormKelolaKomoditas
            // 
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblNama);
            Controls.Add(txtNama);
            Controls.Add(lblSatuan);
            Controls.Add(txtSatuan);
            Controls.Add(lblHarga);
            Controls.Add(txtHarga);
            Controls.Add(lblBiaya);
            Controls.Add(txtBiayaGiling);
            Controls.Add(btnTambah);
            Controls.Add(btnUpdate);
            Controls.Add(btnHapus);
            Controls.Add(dgvKomoditas);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormKelolaKomoditas";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Kelola Komoditas";
            Load += FormKelolaKomoditas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKomoditas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
