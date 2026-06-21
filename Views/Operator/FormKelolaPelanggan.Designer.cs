namespace Millio.Views.Operator
{
    partial class FormKelolaPelanggan
    {
        private System.ComponentModel.IContainer components = null;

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
            lblTelp = new System.Windows.Forms.Label();
            txtNama = new System.Windows.Forms.TextBox();
            txtTelp = new System.Windows.Forms.TextBox();
            lblAlamat = new System.Windows.Forms.Label();
            txtAlamat = new System.Windows.Forms.TextBox();
            btnTambah = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();
            dgvPelanggan = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(239, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kelola Pelanggan (Petani)";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNama.Location = new System.Drawing.Point(20, 60);
            lblNama.Name = "lblNama";
            lblNama.Size = new System.Drawing.Size(48, 19);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama:";
            // 
            // lblTelp
            // 
            lblTelp.AutoSize = true;
            lblTelp.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblTelp.Location = new System.Drawing.Point(20, 100);
            lblTelp.Name = "lblTelp";
            lblTelp.Size = new System.Drawing.Size(61, 19);
            lblTelp.TabIndex = 3;
            lblTelp.Text = "No. Telp:";
            // 
            // txtNama
            // 
            txtNama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNama.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtNama.Location = new System.Drawing.Point(130, 57);
            txtNama.Name = "txtNama";
            txtNama.Size = new System.Drawing.Size(250, 27);
            txtNama.MaxLength = 50;
            txtNama.TabIndex = 2;
            // 
            // txtTelp
            // 
            txtTelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTelp.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtTelp.Location = new System.Drawing.Point(130, 97);
            txtTelp.Name = "txtTelp";
            txtTelp.Size = new System.Drawing.Size(250, 27);
            txtTelp.MaxLength = 15;
            txtTelp.TabIndex = 4;
            // 
            // lblAlamat
            // 
            lblAlamat.AutoSize = true;
            lblAlamat.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblAlamat.Location = new System.Drawing.Point(20, 140);
            lblAlamat.Name = "lblAlamat";
            lblAlamat.Size = new System.Drawing.Size(55, 19);
            lblAlamat.TabIndex = 9;
            lblAlamat.Text = "Alamat:";
            // 
            // txtAlamat
            // 
            txtAlamat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtAlamat.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtAlamat.Location = new System.Drawing.Point(130, 137);
            txtAlamat.Name = "txtAlamat";
            txtAlamat.Size = new System.Drawing.Size(250, 27);
            txtAlamat.TabIndex = 10;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnTambah.Cursor = System.Windows.Forms.Cursors.Hand;
            btnTambah.FlatAppearance.BorderSize = 0;
            btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTambah.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnTambah.ForeColor = System.Drawing.Color.White;
            btnTambah.Location = new System.Drawing.Point(130, 185);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new System.Drawing.Size(110, 35);
            btnTambah.TabIndex = 5;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += BtnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnUpdate.Location = new System.Drawing.Point(245, 185);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(110, 35);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = System.Drawing.Color.FromArgb(183, 28, 28);
            btnHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            btnHapus.FlatAppearance.BorderSize = 0;
            btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHapus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnHapus.ForeColor = System.Drawing.Color.White;
            btnHapus.Location = new System.Drawing.Point(360, 185);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(110, 35);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            // 
            // dgvPelanggan
            // 
            dgvPelanggan.AllowUserToAddRows = false;
            dgvPelanggan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvPelanggan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPelanggan.BackgroundColor = System.Drawing.Color.White;
            dgvPelanggan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvPelanggan.Location = new System.Drawing.Point(20, 235);
            dgvPelanggan.Name = "dgvPelanggan";
            dgvPelanggan.ReadOnly = true;
            dgvPelanggan.RowHeadersVisible = false;
            dgvPelanggan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPelanggan.Size = new System.Drawing.Size(1160, 443);
            dgvPelanggan.TabIndex = 8;
            dgvPelanggan.SelectionChanged += dgvPelanggan_SelectionChanged;
            // 
            // FormKelolaPelanggan
            // 
            BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblNama);
            Controls.Add(txtNama);
            Controls.Add(lblTelp);
            Controls.Add(txtTelp);
            Controls.Add(lblAlamat);
            Controls.Add(txtAlamat);
            Controls.Add(btnTambah);
            Controls.Add(btnUpdate);
            Controls.Add(btnHapus);
            Controls.Add(dgvPelanggan);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormKelolaPelanggan";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Kelola Pelanggan (Petani)";
            ((System.ComponentModel.ISupportInitialize)dgvPelanggan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblTelp;
        private System.Windows.Forms.TextBox txtTelp;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvPelanggan;
    }
}
